using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Data;
using WebApiBlogSample.DTOs;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Controllers;

/// <summary>
/// Контролер для управління постами блогу
/// Надає REST API для операцій CRUD з постами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PostsController : ControllerBase
{
    private readonly BlogDbContext _context;
    private readonly ILogger<PostsController> _logger;

    /// <summary>
    /// Конструктор контролера постів
    /// </summary>
    /// <param name="context">Контекст бази даних</param>
    /// <param name="logger">Логгер для запису подій</param>
    public PostsController(BlogDbContext context, ILogger<PostsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Отримати список постів з фільтрацією та пагінацією
    /// </summary>
    /// <param name="filter">Параметри фільтрації та пагінації</param>
    /// <returns>Пагінований список постів</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<PostSummaryDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<PostSummaryDto>>>> GetPosts([FromQuery] PostFilterDto filter)
    {
        try
        {
            var query = _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .AsQueryable();

            // Застосування фільтрів
            if (filter.AuthorId.HasValue)
            {
                query = query.Where(p => p.AuthorId == filter.AuthorId.Value);
            }

            if (filter.TagId.HasValue)
            {
                query = query.Where(p => p.Tags.Any(t => t.Id == filter.TagId.Value));
            }

            if (filter.IsPublished.HasValue)
            {
                query = query.Where(p => p.IsPublished == filter.IsPublished.Value);
            }

            if (filter.CreatedFrom.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= filter.CreatedFrom.Value);
            }

            if (filter.CreatedTo.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= filter.CreatedTo.Value);
            }

            // Застосування пошуку
            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(p => p.Title.Contains(filter.Search) ||
                                        (p.Summary != null && p.Summary.Contains(filter.Search)) ||
                                        p.Content.Contains(filter.Search));
            }

            // Застосування сортування
            query = filter.SortBy?.ToLower() switch
            {
                "title" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(p => p.Title) 
                    : query.OrderByDescending(p => p.Title),
                "createdat" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(p => p.CreatedAt) 
                    : query.OrderByDescending(p => p.CreatedAt),
                "publishedat" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(p => p.PublishedAt) 
                    : query.OrderByDescending(p => p.PublishedAt),
                "viewcount" => filter.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(p => p.ViewCount) 
                    : query.OrderByDescending(p => p.ViewCount),
                _ => query.OrderByDescending(p => p.CreatedAt) // За замовчуванням сортування за датою створення
            };

            // Підрахунок загальної кількості
            var totalCount = await query.CountAsync();

            // Застосування пагінації
            var posts = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => new PostSummaryDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Summary = p.Summary,
                    Slug = p.Slug,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt,
                    PublishedAt = p.PublishedAt,
                    ViewCount = p.ViewCount,
                    Author = new UserSummaryDto
                    {
                        Id = p.Author.Id,
                        Username = p.Author.Username,
                        FullName = p.Author.FullName
                    },
                    Tags = p.Tags.Select(t => new TagDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Slug = t.Slug,
                        Description = t.Description,
                        Color = t.Color,
                        CreatedAt = t.CreatedAt,
                        IsActive = t.IsActive,
                        PostsCount = t.Posts.Count
                    }).ToList(),
                    CommentsCount = p.Comments.Count,
                    LikesCount = p.Likes.Count
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

            var result = new PagedResultDto<PostSummaryDto>
            {
                Items = posts,
                CurrentPage = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = filter.Page > 1,
                HasNext = filter.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<PostSummaryDto>>.SuccessResult(result, "Пости успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні списку постів");
            return BadRequest(ApiResponseDto<PagedResultDto<PostSummaryDto>>.ErrorResult("Помилка при отриманні постів"));
        }
    }

    /// <summary>
    /// Отримати пост за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор поста</param>
    /// <returns>Дані поста</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<PostDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<PostDto>>> GetPost(int id)
    {
        try
        {
            var post = await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .Where(p => p.Id == id)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Summary = p.Summary,
                    Content = p.Content,
                    Slug = p.Slug,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    PublishedAt = p.PublishedAt,
                    ViewCount = p.ViewCount,
                    Author = new UserSummaryDto
                    {
                        Id = p.Author.Id,
                        Username = p.Author.Username,
                        FullName = p.Author.FullName
                    },
                    Tags = p.Tags.Select(t => new TagDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Slug = t.Slug,
                        Description = t.Description,
                        Color = t.Color,
                        CreatedAt = t.CreatedAt,
                        IsActive = t.IsActive,
                        PostsCount = t.Posts.Count
                    }).ToList(),
                    CommentsCount = p.Comments.Count,
                    LikesCount = p.Likes.Count
                })
                .FirstOrDefaultAsync();

            if (post == null)
            {
                return NotFound(ApiResponseDto<PostDto>.ErrorResult("Пост не знайдено"));
            }

            // Збільшення лічильника переглядів
            var postEntity = await _context.Posts.FindAsync(id);
            if (postEntity != null)
            {
                postEntity.ViewCount++;
                await _context.SaveChangesAsync();
                post.ViewCount = postEntity.ViewCount;
            }

            return Ok(ApiResponseDto<PostDto>.SuccessResult(post, "Пост успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні поста з ID {PostId}", id);
            return BadRequest(ApiResponseDto<PostDto>.ErrorResult("Помилка при отриманні поста"));
        }
    }

    /// <summary>
    /// Отримати пост за slug
    /// </summary>
    /// <param name="slug">Slug поста</param>
    /// <returns>Дані поста</returns>
    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType(typeof(ApiResponseDto<PostDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<PostDto>>> GetPostBySlug(string slug)
    {
        try
        {
            var post = await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .Where(p => p.Slug == slug)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Summary = p.Summary,
                    Content = p.Content,
                    Slug = p.Slug,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    PublishedAt = p.PublishedAt,
                    ViewCount = p.ViewCount,
                    Author = new UserSummaryDto
                    {
                        Id = p.Author.Id,
                        Username = p.Author.Username,
                        FullName = p.Author.FullName
                    },
                    Tags = p.Tags.Select(t => new TagDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Slug = t.Slug,
                        Description = t.Description,
                        Color = t.Color,
                        CreatedAt = t.CreatedAt,
                        IsActive = t.IsActive,
                        PostsCount = t.Posts.Count
                    }).ToList(),
                    CommentsCount = p.Comments.Count,
                    LikesCount = p.Likes.Count
                })
                .FirstOrDefaultAsync();

            if (post == null)
            {
                return NotFound(ApiResponseDto<PostDto>.ErrorResult("Пост не знайдено"));
            }

            // Збільшення лічильника переглядів
            var postEntity = await _context.Posts.FirstOrDefaultAsync(p => p.Slug == slug);
            if (postEntity != null)
            {
                postEntity.ViewCount++;
                await _context.SaveChangesAsync();
                post.ViewCount = postEntity.ViewCount;
            }

            return Ok(ApiResponseDto<PostDto>.SuccessResult(post, "Пост успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні поста з slug {Slug}", slug);
            return BadRequest(ApiResponseDto<PostDto>.ErrorResult("Помилка при отриманні поста"));
        }
    }

    /// <summary>
    /// Створити новий пост
    /// </summary>
    /// <param name="createPostDto">Дані для створення поста</param>
    /// <returns>Створений пост</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<PostDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<PostDto>>> CreatePost([FromBody] CreatePostDto createPostDto)
    {
        try
        {
            // Перевірка існування автора
            var authorExists = await _context.Users.AnyAsync(u => u.Id == createPostDto.AuthorId);
            if (!authorExists)
            {
                return NotFound(ApiResponseDto<PostDto>.ErrorResult("Автора не знайдено"));
            }

            // Перевірка унікальності slug (якщо вказаний)
            if (!string.IsNullOrEmpty(createPostDto.Slug))
            {
                var existingPost = await _context.Posts.FirstOrDefaultAsync(p => p.Slug == createPostDto.Slug);
                if (existingPost != null)
                {
                    return Conflict(ApiResponseDto<PostDto>.ErrorResult("Пост з таким slug вже існує"));
                }
            }

            // Генерація slug з заголовка, якщо не вказаний
            var slug = createPostDto.Slug ?? GenerateSlug(createPostDto.Title);

            var post = new Post
            {
                Title = createPostDto.Title,
                Summary = createPostDto.Summary,
                Content = createPostDto.Content,
                Slug = slug,
                IsPublished = createPostDto.IsPublished,
                AuthorId = createPostDto.AuthorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                PublishedAt = createPostDto.IsPublished ? DateTime.UtcNow : null
            };

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            // Додавання тегів
            if (createPostDto.TagIds.Any())
            {
                var tags = await _context.Tags.Where(t => createPostDto.TagIds.Contains(t.Id)).ToListAsync();
                post.Tags = tags;
                await _context.SaveChangesAsync();
            }

            // Отримання створеного поста з усіма зв'язками
            var createdPost = await GetPostById(post.Id);

            _logger.LogInformation("Створено новий пост з ID {PostId}", post.Id);
            return CreatedAtAction(nameof(GetPost), new { id = post.Id },
                ApiResponseDto<PostDto>.SuccessResult(createdPost, "Пост успішно створений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при створенні поста");
            return BadRequest(ApiResponseDto<PostDto>.ErrorResult("Помилка при створенні поста"));
        }
    }

    /// <summary>
    /// Оновити пост
    /// </summary>
    /// <param name="id">Ідентифікатор поста</param>
    /// <param name="updatePostDto">Дані для оновлення</param>
    /// <returns>Оновлений пост</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<PostDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<PostDto>>> UpdatePost(int id, [FromBody] UpdatePostDto updatePostDto)
    {
        try
        {
            var post = await _context.Posts.Include(p => p.Tags).FirstOrDefaultAsync(p => p.Id == id);
            if (post == null)
            {
                return NotFound(ApiResponseDto<PostDto>.ErrorResult("Пост не знайдено"));
            }

            // Перевірка унікальності slug (якщо змінюється)
            if (!string.IsNullOrEmpty(updatePostDto.Slug) && updatePostDto.Slug != post.Slug)
            {
                var existingPost = await _context.Posts.FirstOrDefaultAsync(p => p.Slug == updatePostDto.Slug && p.Id != id);
                if (existingPost != null)
                {
                    return Conflict(ApiResponseDto<PostDto>.ErrorResult("Пост з таким slug вже існує"));
                }
                post.Slug = updatePostDto.Slug;
            }

            // Оновлення полів
            if (!string.IsNullOrEmpty(updatePostDto.Title))
            {
                post.Title = updatePostDto.Title;
                // Генерація нового slug з заголовка, якщо slug не вказаний явно
                if (string.IsNullOrEmpty(updatePostDto.Slug))
                {
                    post.Slug = GenerateSlug(updatePostDto.Title);
                }
            }

            if (updatePostDto.Summary != null)
                post.Summary = updatePostDto.Summary;

            if (!string.IsNullOrEmpty(updatePostDto.Content))
                post.Content = updatePostDto.Content;

            if (updatePostDto.IsPublished.HasValue)
            {
                var wasPublished = post.IsPublished;
                post.IsPublished = updatePostDto.IsPublished.Value;

                // Встановлення дати публікації
                if (!wasPublished && post.IsPublished)
                {
                    post.PublishedAt = DateTime.UtcNow;
                }
                else if (wasPublished && !post.IsPublished)
                {
                    post.PublishedAt = null;
                }
            }

            post.UpdatedAt = DateTime.UtcNow;

            // Оновлення тегів
            if (updatePostDto.TagIds != null)
            {
                post.Tags.Clear();
                if (updatePostDto.TagIds.Any())
                {
                    var tags = await _context.Tags.Where(t => updatePostDto.TagIds.Contains(t.Id)).ToListAsync();
                    foreach (var tag in tags)
                    {
                        post.Tags.Add(tag);
                    }
                }
            }

            await _context.SaveChangesAsync();

            // Отримання оновленого поста
            var updatedPost = await GetPostById(post.Id);

            _logger.LogInformation("Оновлено пост з ID {PostId}", id);
            return Ok(ApiResponseDto<PostDto>.SuccessResult(updatedPost, "Пост успішно оновлений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні поста з ID {PostId}", id);
            return BadRequest(ApiResponseDto<PostDto>.ErrorResult("Помилка при оновленні поста"));
        }
    }

    /// <summary>
    /// Видалити пост
    /// </summary>
    /// <param name="id">Ідентифікатор поста</param>
    /// <returns>Результат операції видалення</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<object>>> DeletePost(int id)
    {
        try
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResult("Пост не знайдено"));
            }

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Видалено пост з ID {PostId}", id);
            return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Пост успішно видалений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні поста з ID {PostId}", id);
            return BadRequest(ApiResponseDto<object>.ErrorResult("Помилка при видаленні поста"));
        }
    }

    /// <summary>
    /// Допоміжний метод для отримання поста за ID з усіма зв'язками
    /// </summary>
    /// <param name="id">Ідентифікатор поста</param>
    /// <returns>Дані поста</returns>
    private async Task<PostDto> GetPostById(int id)
    {
        return await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Tags)
            .Where(p => p.Id == id)
            .Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Summary = p.Summary,
                Content = p.Content,
                Slug = p.Slug,
                IsPublished = p.IsPublished,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                PublishedAt = p.PublishedAt,
                ViewCount = p.ViewCount,
                Author = new UserSummaryDto
                {
                    Id = p.Author.Id,
                    Username = p.Author.Username,
                    FullName = p.Author.FullName
                },
                Tags = p.Tags.Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Slug = t.Slug,
                    Description = t.Description,
                    Color = t.Color,
                    CreatedAt = t.CreatedAt,
                    IsActive = t.IsActive,
                    PostsCount = t.Posts.Count
                }).ToList(),
                CommentsCount = p.Comments.Count,
                LikesCount = p.Likes.Count
            })
            .FirstAsync();
    }

    /// <summary>
    /// Допоміжний метод для генерації slug з заголовка
    /// </summary>
    /// <param name="title">Заголовок поста</param>
    /// <returns>Згенерований slug</returns>
    private static string GenerateSlug(string title)
    {
        // Простий алгоритм генерації slug
        // В реальному проекті варто використовувати більш складну логіку
        // з підтримкою Unicode та кращою обробкою спеціальних символів
        return title.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "")
            .Replace(".", "")
            .Replace(",", "")
            .Replace("!", "")
            .Replace("?", "")
            .Replace(":", "")
            .Replace(";", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace("[", "")
            .Replace("]", "")
            .Replace("{", "")
            .Replace("}", "")
            .Replace("/", "-")
            .Replace("\\", "-")
            .Replace("|", "-")
            .Replace("&", "and")
            .Replace("--", "-")
            .Trim('-');
    }
}
