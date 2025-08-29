using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Data;
using WebApiBlogSample.DTOs;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Controllers;

/// <summary>
/// Контролер для управління користувачами
/// Надає REST API для операцій CRUD з користувачами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly BlogDbContext _context;
    private readonly ILogger<UsersController> _logger;

    /// <summary>
    /// Конструктор контролера користувачів
    /// </summary>
    /// <param name="context">Контекст бази даних</param>
    /// <param name="logger">Логгер для запису подій</param>
    public UsersController(BlogDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Отримати список всіх користувачів з пагінацією
    /// </summary>
    /// <param name="pagination">Параметри пагінації та фільтрації</param>
    /// <returns>Пагінований список користувачів</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<UserDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<UserDto>>>> GetUsers([FromQuery] PaginationDto pagination)
    {
        try
        {
            var query = _context.Users.AsQueryable();

            // Застосування пошуку
            if (!string.IsNullOrEmpty(pagination.Search))
            {
                query = query.Where(u => u.Username.Contains(pagination.Search) ||
                                        u.Email.Contains(pagination.Search) ||
                                        (u.FullName != null && u.FullName.Contains(pagination.Search)));
            }

            // Застосування сортування
            query = pagination.SortBy?.ToLower() switch
            {
                "username" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(u => u.Username) 
                    : query.OrderByDescending(u => u.Username),
                "email" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(u => u.Email) 
                    : query.OrderByDescending(u => u.Email),
                "createdat" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(u => u.CreatedAt) 
                    : query.OrderByDescending(u => u.CreatedAt),
                _ => query.OrderByDescending(u => u.CreatedAt) // За замовчуванням сортування за датою створення
            };

            // Підрахунок загальної кількості
            var totalCount = await query.CountAsync();

            // Застосування пагінації
            var users = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FullName = u.FullName,
                    Bio = u.Bio,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive,
                    PostsCount = u.Posts.Count,
                    CommentsCount = u.Comments.Count
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

            var result = new PagedResultDto<UserDto>
            {
                Items = users,
                CurrentPage = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = pagination.Page > 1,
                HasNext = pagination.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<UserDto>>.SuccessResult(result, "Користувачі успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні списку користувачів");
            return BadRequest(ApiResponseDto<PagedResultDto<UserDto>>.ErrorResult("Помилка при отриманні користувачів"));
        }
    }

    /// <summary>
    /// Отримати користувача за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор користувача</param>
    /// <returns>Дані користувача</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<UserDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> GetUser(int id)
    {
        try
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FullName = u.FullName,
                    Bio = u.Bio,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive,
                    PostsCount = u.Posts.Count,
                    CommentsCount = u.Comments.Count
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(ApiResponseDto<UserDto>.ErrorResult("Користувача не знайдено"));
            }

            return Ok(ApiResponseDto<UserDto>.SuccessResult(user, "Користувач успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні користувача з ID {UserId}", id);
            return BadRequest(ApiResponseDto<UserDto>.ErrorResult("Помилка при отриманні користувача"));
        }
    }

    /// <summary>
    /// Створити нового користувача
    /// </summary>
    /// <param name="createUserDto">Дані для створення користувача</param>
    /// <returns>Створений користувач</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<UserDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        try
        {
            // Перевірка на унікальність username та email
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == createUserDto.Username || u.Email == createUserDto.Email);

            if (existingUser != null)
            {
                var conflictField = existingUser.Username == createUserDto.Username ? "ім'я користувача" : "електронна пошта";
                return Conflict(ApiResponseDto<UserDto>.ErrorResult($"Користувач з таким {conflictField} вже існує"));
            }

            var user = new User
            {
                Username = createUserDto.Username,
                Email = createUserDto.Email,
                FullName = createUserDto.FullName,
                Bio = createUserDto.Bio,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Bio = user.Bio,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                PostsCount = 0,
                CommentsCount = 0
            };

            _logger.LogInformation("Створено нового користувача з ID {UserId}", user.Id);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id },
                ApiResponseDto<UserDto>.SuccessResult(userDto, "Користувач успішно створений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при створенні користувача");
            return BadRequest(ApiResponseDto<UserDto>.ErrorResult("Помилка при створенні користувача"));
        }
    }

    /// <summary>
    /// Оновити дані користувача
    /// </summary>
    /// <param name="id">Ідентифікатор користувача</param>
    /// <param name="updateUserDto">Дані для оновлення</param>
    /// <returns>Оновлений користувач</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<UserDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponseDto<UserDto>.ErrorResult("Користувача не знайдено"));
            }

            // Перевірка на унікальність email (якщо змінюється)
            if (!string.IsNullOrEmpty(updateUserDto.Email) && updateUserDto.Email != user.Email)
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == updateUserDto.Email && u.Id != id);

                if (existingUser != null)
                {
                    return Conflict(ApiResponseDto<UserDto>.ErrorResult("Користувач з такою електронною поштою вже існує"));
                }
                user.Email = updateUserDto.Email;
            }

            // Оновлення полів
            if (!string.IsNullOrEmpty(updateUserDto.FullName))
                user.FullName = updateUserDto.FullName;

            if (updateUserDto.Bio != null)
                user.Bio = updateUserDto.Bio;

            if (updateUserDto.IsActive.HasValue)
                user.IsActive = updateUserDto.IsActive.Value;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Bio = user.Bio,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                PostsCount = await _context.Posts.CountAsync(p => p.AuthorId == user.Id),
                CommentsCount = await _context.Comments.CountAsync(c => c.AuthorId == user.Id)
            };

            _logger.LogInformation("Оновлено користувача з ID {UserId}", id);
            return Ok(ApiResponseDto<UserDto>.SuccessResult(userDto, "Користувач успішно оновлений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні користувача з ID {UserId}", id);
            return BadRequest(ApiResponseDto<UserDto>.ErrorResult("Помилка при оновленні користувача"));
        }
    }

    /// <summary>
    /// Видалити користувача
    /// </summary>
    /// <param name="id">Ідентифікатор користувача</param>
    /// <returns>Результат операції видалення</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<object>>> DeleteUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResult("Користувача не знайдено"));
            }

            // Перевірка чи є у користувача пости або коментарі
            var hasContent = await _context.Posts.AnyAsync(p => p.AuthorId == id) ||
                           await _context.Comments.AnyAsync(c => c.AuthorId == id);

            if (hasContent)
            {
                // Замість видалення, деактивуємо користувача
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Деактивовано користувача з ID {UserId} (має контент)", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Користувач деактивований (має пости або коментарі)"));
            }
            else
            {
                // Повне видалення користувача без контенту
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Видалено користувача з ID {UserId}", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Користувач успішно видалений"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні користувача з ID {UserId}", id);
            return BadRequest(ApiResponseDto<object>.ErrorResult("Помилка при видаленні користувача"));
        }
    }

    /// <summary>
    /// Отримати пости користувача
    /// </summary>
    /// <param name="id">Ідентифікатор користувача</param>
    /// <param name="pagination">Параметри пагінації</param>
    /// <returns>Список постів користувача</returns>
    [HttpGet("{id}/posts")]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<PostSummaryDto>>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<PostSummaryDto>>>> GetUserPosts(int id, [FromQuery] PaginationDto pagination)
    {
        try
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == id);
            if (!userExists)
            {
                return NotFound(ApiResponseDto<PagedResultDto<PostSummaryDto>>.ErrorResult("Користувача не знайдено"));
            }

            var query = _context.Posts
                .Where(p => p.AuthorId == id)
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .AsQueryable();

            // Застосування пошуку
            if (!string.IsNullOrEmpty(pagination.Search))
            {
                query = query.Where(p => p.Title.Contains(pagination.Search) ||
                                        (p.Summary != null && p.Summary.Contains(pagination.Search)));
            }

            // Сортування
            query = pagination.SortBy?.ToLower() switch
            {
                "title" => pagination.SortDirection.ToLower() == "asc"
                    ? query.OrderBy(p => p.Title)
                    : query.OrderByDescending(p => p.Title),
                "createdat" => pagination.SortDirection.ToLower() == "asc"
                    ? query.OrderBy(p => p.CreatedAt)
                    : query.OrderByDescending(p => p.CreatedAt),
                "publishedat" => pagination.SortDirection.ToLower() == "asc"
                    ? query.OrderBy(p => p.PublishedAt)
                    : query.OrderByDescending(p => p.PublishedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var posts = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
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

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

            var result = new PagedResultDto<PostSummaryDto>
            {
                Items = posts,
                CurrentPage = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = pagination.Page > 1,
                HasNext = pagination.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<PostSummaryDto>>.SuccessResult(result, "Пости користувача успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні постів користувача з ID {UserId}", id);
            return BadRequest(ApiResponseDto<PagedResultDto<PostSummaryDto>>.ErrorResult("Помилка при отриманні постів користувача"));
        }
    }
}
