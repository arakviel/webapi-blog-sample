using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Data;
using WebApiBlogSample.DTOs;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Controllers;

/// <summary>
/// Контролер для управління коментарями
/// Надає REST API для операцій CRUD з коментарями
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly BlogDbContext _context;
    private readonly ILogger<CommentsController> _logger;

    /// <summary>
    /// Конструктор контролера коментарів
    /// </summary>
    /// <param name="context">Контекст бази даних</param>
    /// <param name="logger">Логгер для запису подій</param>
    public CommentsController(BlogDbContext context, ILogger<CommentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Отримати список коментарів з фільтрацією та пагінацією
    /// </summary>
    /// <param name="filter">Параметри фільтрації та пагінації</param>
    /// <returns>Пагінований список коментарів</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<CommentSummaryDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<CommentSummaryDto>>>> GetComments([FromQuery] CommentFilterDto filter)
    {
        try
        {
            var query = _context.Comments
                .Include(c => c.Author)
                .AsQueryable();

            // Застосування фільтрів
            if (filter.PostId.HasValue)
            {
                query = query.Where(c => c.PostId == filter.PostId.Value);
            }

            if (filter.AuthorId.HasValue)
            {
                query = query.Where(c => c.AuthorId == filter.AuthorId.Value);
            }

            if (filter.IsApproved.HasValue)
            {
                query = query.Where(c => c.IsApproved == filter.IsApproved.Value);
            }

            if (filter.ParentCommentId.HasValue)
            {
                query = query.Where(c => c.ParentCommentId == filter.ParentCommentId.Value);
            }

            // Застосування пошуку
            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(c => c.Content.Contains(filter.Search));
            }

            // Застосування сортування
            query = filter.SortBy?.ToLower() switch
            {
                "content" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(c => c.Content) 
                    : query.OrderByDescending(c => c.Content),
                "createdat" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(c => c.CreatedAt) 
                    : query.OrderByDescending(c => c.CreatedAt),
                "author" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(c => c.Author.Username) 
                    : query.OrderByDescending(c => c.Author.Username),
                _ => query.OrderByDescending(c => c.CreatedAt) // За замовчуванням сортування за датою створення
            };

            // Підрахунок загальної кількості
            var totalCount = await query.CountAsync();

            // Застосування пагінації
            var comments = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new CommentSummaryDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    IsApproved = c.IsApproved,
                    PostId = c.PostId,
                    ParentCommentId = c.ParentCommentId,
                    Author = new UserSummaryDto
                    {
                        Id = c.Author.Id,
                        Username = c.Author.Username,
                        FullName = c.Author.FullName
                    },
                    RepliesCount = c.Replies.Count,
                    LikesCount = c.Likes.Count
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

            var result = new PagedResultDto<CommentSummaryDto>
            {
                Items = comments,
                CurrentPage = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = filter.Page > 1,
                HasNext = filter.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<CommentSummaryDto>>.SuccessResult(result, "Коментарі успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні списку коментарів");
            return BadRequest(ApiResponseDto<PagedResultDto<CommentSummaryDto>>.ErrorResult("Помилка при отриманні коментарів"));
        }
    }

    /// <summary>
    /// Отримати коментар за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор коментаря</param>
    /// <returns>Дані коментаря</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<CommentDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<CommentDto>>> GetComment(int id)
    {
        try
        {
            var comment = await GetCommentWithReplies(id);

            if (comment == null)
            {
                return NotFound(ApiResponseDto<CommentDto>.ErrorResult("Коментар не знайдено"));
            }

            return Ok(ApiResponseDto<CommentDto>.SuccessResult(comment, "Коментар успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні коментаря з ID {CommentId}", id);
            return BadRequest(ApiResponseDto<CommentDto>.ErrorResult("Помилка при отриманні коментаря"));
        }
    }

    /// <summary>
    /// Створити новий коментар
    /// </summary>
    /// <param name="createCommentDto">Дані для створення коментаря</param>
    /// <returns>Створений коментар</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<CommentDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<CommentDto>>> CreateComment([FromBody] CreateCommentDto createCommentDto)
    {
        try
        {
            // Перевірка існування поста
            var postExists = await _context.Posts.AnyAsync(p => p.Id == createCommentDto.PostId);
            if (!postExists)
            {
                return NotFound(ApiResponseDto<CommentDto>.ErrorResult("Пост не знайдено"));
            }

            // Перевірка існування автора
            var authorExists = await _context.Users.AnyAsync(u => u.Id == createCommentDto.AuthorId);
            if (!authorExists)
            {
                return NotFound(ApiResponseDto<CommentDto>.ErrorResult("Автора не знайдено"));
            }

            // Перевірка існування батьківського коментаря (якщо вказаний)
            if (createCommentDto.ParentCommentId.HasValue)
            {
                var parentExists = await _context.Comments.AnyAsync(c => c.Id == createCommentDto.ParentCommentId.Value);
                if (!parentExists)
                {
                    return NotFound(ApiResponseDto<CommentDto>.ErrorResult("Батьківський коментар не знайдено"));
                }
            }

            var comment = new Comment
            {
                Content = createCommentDto.Content,
                PostId = createCommentDto.PostId,
                AuthorId = createCommentDto.AuthorId,
                ParentCommentId = createCommentDto.ParentCommentId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsApproved = true // За замовчуванням схвалюємо коментарі
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            // Отримання створеного коментаря з усіма зв'язками
            var createdComment = await GetCommentWithReplies(comment.Id);

            _logger.LogInformation("Створено новий коментар з ID {CommentId}", comment.Id);
            return CreatedAtAction(nameof(GetComment), new { id = comment.Id },
                ApiResponseDto<CommentDto>.SuccessResult(createdComment!, "Коментар успішно створений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при створенні коментаря");
            return BadRequest(ApiResponseDto<CommentDto>.ErrorResult("Помилка при створенні коментаря"));
        }
    }

    /// <summary>
    /// Оновити коментар
    /// </summary>
    /// <param name="id">Ідентифікатор коментаря</param>
    /// <param name="updateCommentDto">Дані для оновлення</param>
    /// <returns>Оновлений коментар</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<CommentDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<CommentDto>>> UpdateComment(int id, [FromBody] UpdateCommentDto updateCommentDto)
    {
        try
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound(ApiResponseDto<CommentDto>.ErrorResult("Коментар не знайдено"));
            }

            // Оновлення полів
            if (!string.IsNullOrEmpty(updateCommentDto.Content))
                comment.Content = updateCommentDto.Content;

            if (updateCommentDto.IsApproved.HasValue)
                comment.IsApproved = updateCommentDto.IsApproved.Value;

            comment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Отримання оновленого коментаря
            var updatedComment = await GetCommentWithReplies(comment.Id);

            _logger.LogInformation("Оновлено коментар з ID {CommentId}", id);
            return Ok(ApiResponseDto<CommentDto>.SuccessResult(updatedComment!, "Коментар успішно оновлений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні коментаря з ID {CommentId}", id);
            return BadRequest(ApiResponseDto<CommentDto>.ErrorResult("Помилка при оновленні коментаря"));
        }
    }

    /// <summary>
    /// Видалити коментар
    /// </summary>
    /// <param name="id">Ідентифікатор коментаря</param>
    /// <returns>Результат операції видалення</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<object>>> DeleteComment(int id)
    {
        try
        {
            var comment = await _context.Comments.Include(c => c.Replies).FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResult("Коментар не знайдено"));
            }

            // Перевірка чи є дочірні коментарі
            if (comment.Replies.Any())
            {
                // Замість видалення, змінюємо контент на "[видалено]"
                comment.Content = "[Коментар видалено]";
                comment.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Позначено коментар як видалений з ID {CommentId} (має відповіді)", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Коментар позначений як видалений (має відповіді)"));
            }
            else
            {
                // Повне видалення коментаря без відповідей
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Видалено коментар з ID {CommentId}", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Коментар успішно видалений"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні коментаря з ID {CommentId}", id);
            return BadRequest(ApiResponseDto<object>.ErrorResult("Помилка при видаленні коментаря"));
        }
    }

    /// <summary>
    /// Допоміжний метод для отримання коментаря з відповідями
    /// </summary>
    /// <param name="id">Ідентифікатор коментаря</param>
    /// <returns>Дані коментаря з відповідями</returns>
    private async Task<CommentDto?> GetCommentWithReplies(int id)
    {
        return await _context.Comments
            .Include(c => c.Author)
            .Include(c => c.Replies)
                .ThenInclude(r => r.Author)
            .Where(c => c.Id == id)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                IsApproved = c.IsApproved,
                PostId = c.PostId,
                ParentCommentId = c.ParentCommentId,
                Author = new UserSummaryDto
                {
                    Id = c.Author.Id,
                    Username = c.Author.Username,
                    FullName = c.Author.FullName
                },
                Replies = c.Replies.Select(r => new CommentDto
                {
                    Id = r.Id,
                    Content = r.Content,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt,
                    IsApproved = r.IsApproved,
                    PostId = r.PostId,
                    ParentCommentId = r.ParentCommentId,
                    Author = new UserSummaryDto
                    {
                        Id = r.Author.Id,
                        Username = r.Author.Username,
                        FullName = r.Author.FullName
                    },
                    Replies = new List<CommentDto>(), // Не завантажуємо вкладені відповіді для простоти
                    LikesCount = r.Likes.Count
                }).ToList(),
                LikesCount = c.Likes.Count
            })
            .FirstOrDefaultAsync();
    }
}
