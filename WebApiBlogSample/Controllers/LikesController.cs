using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Data;
using WebApiBlogSample.DTOs;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Controllers;

/// <summary>
/// Контролер для управління лайками
/// Надає REST API для операцій з лайками постів та коментарів
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LikesController : ControllerBase
{
    private readonly BlogDbContext _context;
    private readonly ILogger<LikesController> _logger;

    /// <summary>
    /// Конструктор контролера лайків
    /// </summary>
    /// <param name="context">Контекст бази даних</param>
    /// <param name="logger">Логгер для запису подій</param>
    public LikesController(BlogDbContext context, ILogger<LikesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Поставити або зняти лайк
    /// </summary>
    /// <param name="createLikeDto">Дані для створення лайка</param>
    /// <param name="userId">Ідентифікатор користувача (в реальному проекті отримується з токена)</param>
    /// <returns>Результат операції</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<LikeDto>), 201)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<object>>> ToggleLike([FromBody] CreateLikeDto createLikeDto, [FromQuery] int userId)
    {
        try
        {
            // Валідація: лайк може бути тільки для поста АБО коментаря
            if ((createLikeDto.PostId == null && createLikeDto.CommentId == null) ||
                (createLikeDto.PostId != null && createLikeDto.CommentId != null))
            {
                return BadRequest(ApiResponseDto<object>.ErrorResult("Лайк може бути тільки для поста або коментаря"));
            }

            // Перевірка існування користувача
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return NotFound(ApiResponseDto<object>.ErrorResult("Користувача не знайдено"));
            }

            // Перевірка існування поста або коментаря
            if (createLikeDto.PostId.HasValue)
            {
                var postExists = await _context.Posts.AnyAsync(p => p.Id == createLikeDto.PostId.Value);
                if (!postExists)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Пост не знайдено"));
                }
            }

            if (createLikeDto.CommentId.HasValue)
            {
                var commentExists = await _context.Comments.AnyAsync(c => c.Id == createLikeDto.CommentId.Value);
                if (!commentExists)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Коментар не знайдено"));
                }
            }

            // Перевірка чи вже існує лайк від цього користувача
            var existingLike = await _context.Likes
                .FirstOrDefaultAsync(l => l.UserId == userId &&
                                         l.PostId == createLikeDto.PostId &&
                                         l.CommentId == createLikeDto.CommentId);

            if (existingLike != null)
            {
                // Зняти лайк
                _context.Likes.Remove(existingLike);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Знято лайк з ID {LikeId} від користувача {UserId}", existingLike.Id, userId);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Лайк знято"));
            }
            else
            {
                // Поставити лайк
                var like = new Like
                {
                    UserId = userId,
                    PostId = createLikeDto.PostId,
                    CommentId = createLikeDto.CommentId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Likes.Add(like);
                await _context.SaveChangesAsync();

                // Отримання створеного лайка з користувачем
                var likeDto = await _context.Likes
                    .Include(l => l.User)
                    .Where(l => l.Id == like.Id)
                    .Select(l => new LikeDto
                    {
                        Id = l.Id,
                        CreatedAt = l.CreatedAt,
                        PostId = l.PostId,
                        CommentId = l.CommentId,
                        User = new UserSummaryDto
                        {
                            Id = l.User.Id,
                            Username = l.User.Username,
                            FullName = l.User.FullName
                        }
                    })
                    .FirstAsync();

                _logger.LogInformation("Поставлено лайк з ID {LikeId} від користувача {UserId}", like.Id, userId);
                return CreatedAtAction(nameof(GetLike), new { id = like.Id }, 
                    ApiResponseDto<LikeDto>.SuccessResult(likeDto, "Лайк поставлено"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при роботі з лайком");
            return BadRequest(ApiResponseDto<object>.ErrorResult("Помилка при роботі з лайком"));
        }
    }

    /// <summary>
    /// Отримати лайк за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор лайка</param>
    /// <returns>Дані лайка</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<LikeDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<LikeDto>>> GetLike(int id)
    {
        try
        {
            var like = await _context.Likes
                .Include(l => l.User)
                .Where(l => l.Id == id)
                .Select(l => new LikeDto
                {
                    Id = l.Id,
                    CreatedAt = l.CreatedAt,
                    PostId = l.PostId,
                    CommentId = l.CommentId,
                    User = new UserSummaryDto
                    {
                        Id = l.User.Id,
                        Username = l.User.Username,
                        FullName = l.User.FullName
                    }
                })
                .FirstOrDefaultAsync();

            if (like == null)
            {
                return NotFound(ApiResponseDto<LikeDto>.ErrorResult("Лайк не знайдено"));
            }

            return Ok(ApiResponseDto<LikeDto>.SuccessResult(like, "Лайк успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні лайка з ID {LikeId}", id);
            return BadRequest(ApiResponseDto<LikeDto>.ErrorResult("Помилка при отриманні лайка"));
        }
    }

    /// <summary>
    /// Отримати лайки поста
    /// </summary>
    /// <param name="postId">Ідентифікатор поста</param>
    /// <param name="pagination">Параметри пагінації</param>
    /// <returns>Список лайків поста</returns>
    [HttpGet("post/{postId}")]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<LikeDto>>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<LikeDto>>>> GetPostLikes(int postId, [FromQuery] PaginationDto pagination)
    {
        try
        {
            // Перевірка існування поста
            var postExists = await _context.Posts.AnyAsync(p => p.Id == postId);
            if (!postExists)
            {
                return NotFound(ApiResponseDto<PagedResultDto<LikeDto>>.ErrorResult("Пост не знайдено"));
            }

            var query = _context.Likes
                .Include(l => l.User)
                .Where(l => l.PostId == postId);

            // Сортування
            query = pagination.SortDirection.ToLower() == "asc" 
                ? query.OrderBy(l => l.CreatedAt) 
                : query.OrderByDescending(l => l.CreatedAt);

            var totalCount = await query.CountAsync();

            var likes = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(l => new LikeDto
                {
                    Id = l.Id,
                    CreatedAt = l.CreatedAt,
                    PostId = l.PostId,
                    CommentId = l.CommentId,
                    User = new UserSummaryDto
                    {
                        Id = l.User.Id,
                        Username = l.User.Username,
                        FullName = l.User.FullName
                    }
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

            var result = new PagedResultDto<LikeDto>
            {
                Items = likes,
                CurrentPage = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = pagination.Page > 1,
                HasNext = pagination.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<LikeDto>>.SuccessResult(result, "Лайки поста успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні лайків поста з ID {PostId}", postId);
            return BadRequest(ApiResponseDto<PagedResultDto<LikeDto>>.ErrorResult("Помилка при отриманні лайків поста"));
        }
    }

    /// <summary>
    /// Отримати лайки коментаря
    /// </summary>
    /// <param name="commentId">Ідентифікатор коментаря</param>
    /// <param name="pagination">Параметри пагінації</param>
    /// <returns>Список лайків коментаря</returns>
    [HttpGet("comment/{commentId}")]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<LikeDto>>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<LikeDto>>>> GetCommentLikes(int commentId, [FromQuery] PaginationDto pagination)
    {
        try
        {
            // Перевірка існування коментаря
            var commentExists = await _context.Comments.AnyAsync(c => c.Id == commentId);
            if (!commentExists)
            {
                return NotFound(ApiResponseDto<PagedResultDto<LikeDto>>.ErrorResult("Коментар не знайдено"));
            }

            var query = _context.Likes
                .Include(l => l.User)
                .Where(l => l.CommentId == commentId);

            // Сортування
            query = pagination.SortDirection.ToLower() == "asc" 
                ? query.OrderBy(l => l.CreatedAt) 
                : query.OrderByDescending(l => l.CreatedAt);

            var totalCount = await query.CountAsync();

            var likes = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(l => new LikeDto
                {
                    Id = l.Id,
                    CreatedAt = l.CreatedAt,
                    PostId = l.PostId,
                    CommentId = l.CommentId,
                    User = new UserSummaryDto
                    {
                        Id = l.User.Id,
                        Username = l.User.Username,
                        FullName = l.User.FullName
                    }
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

            var result = new PagedResultDto<LikeDto>
            {
                Items = likes,
                CurrentPage = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = pagination.Page > 1,
                HasNext = pagination.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<LikeDto>>.SuccessResult(result, "Лайки коментаря успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні лайків коментаря з ID {CommentId}", commentId);
            return BadRequest(ApiResponseDto<PagedResultDto<LikeDto>>.ErrorResult("Помилка при отриманні лайків коментаря"));
        }
    }
}
