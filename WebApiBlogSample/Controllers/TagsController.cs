using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Data;
using WebApiBlogSample.DTOs;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Controllers;

/// <summary>
/// Контролер для управління тегами
/// Надає REST API для операцій CRUD з тегами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TagsController : ControllerBase
{
    private readonly BlogDbContext _context;
    private readonly ILogger<TagsController> _logger;

    /// <summary>
    /// Конструктор контролера тегів
    /// </summary>
    /// <param name="context">Контекст бази даних</param>
    /// <param name="logger">Логгер для запису подій</param>
    public TagsController(BlogDbContext context, ILogger<TagsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Отримати список всіх тегів з пагінацією
    /// </summary>
    /// <param name="pagination">Параметри пагінації та фільтрації</param>
    /// <returns>Пагінований список тегів</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<TagDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<TagDto>>>> GetTags([FromQuery] PaginationDto pagination)
    {
        try
        {
            var query = _context.Tags.AsQueryable();

            // Застосування пошуку
            if (!string.IsNullOrEmpty(pagination.Search))
            {
                query = query.Where(t => t.Name.Contains(pagination.Search) ||
                                        (t.Description != null && t.Description.Contains(pagination.Search)));
            }

            // Застосування сортування
            query = pagination.SortBy?.ToLower() switch
            {
                "name" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(t => t.Name) 
                    : query.OrderByDescending(t => t.Name),
                "createdat" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(t => t.CreatedAt) 
                    : query.OrderByDescending(t => t.CreatedAt),
                "postscount" => pagination.SortDirection.ToLower() == "asc" 
                    ? query.OrderBy(t => t.Posts.Count) 
                    : query.OrderByDescending(t => t.Posts.Count),
                _ => query.OrderBy(t => t.Name) // За замовчуванням сортування за назвою
            };

            // Підрахунок загальної кількості
            var totalCount = await query.CountAsync();

            // Застосування пагінації
            var tags = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Slug = t.Slug,
                    Description = t.Description,
                    Color = t.Color,
                    CreatedAt = t.CreatedAt,
                    IsActive = t.IsActive,
                    PostsCount = t.Posts.Count
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

            var result = new PagedResultDto<TagDto>
            {
                Items = tags,
                CurrentPage = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPrevious = pagination.Page > 1,
                HasNext = pagination.Page < totalPages
            };

            return Ok(ApiResponseDto<PagedResultDto<TagDto>>.SuccessResult(result, "Теги успішно отримані"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні списку тегів");
            return BadRequest(ApiResponseDto<PagedResultDto<TagDto>>.ErrorResult("Помилка при отриманні тегів"));
        }
    }

    /// <summary>
    /// Отримати тег за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор тегу</param>
    /// <returns>Дані тегу</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<TagDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponseDto<TagDto>>> GetTag(int id)
    {
        try
        {
            var tag = await _context.Tags
                .Where(t => t.Id == id)
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Slug = t.Slug,
                    Description = t.Description,
                    Color = t.Color,
                    CreatedAt = t.CreatedAt,
                    IsActive = t.IsActive,
                    PostsCount = t.Posts.Count
                })
                .FirstOrDefaultAsync();

            if (tag == null)
            {
                return NotFound(ApiResponseDto<TagDto>.ErrorResult("Тег не знайдено"));
            }

            return Ok(ApiResponseDto<TagDto>.SuccessResult(tag, "Тег успішно отриманий"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні тегу з ID {TagId}", id);
            return BadRequest(ApiResponseDto<TagDto>.ErrorResult("Помилка при отриманні тегу"));
        }
    }

    /// <summary>
    /// Створити новий тег
    /// </summary>
    /// <param name="createTagDto">Дані для створення тегу</param>
    /// <returns>Створений тег</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<TagDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<TagDto>>> CreateTag([FromBody] CreateTagDto createTagDto)
    {
        try
        {
            // Перевірка на унікальність назви
            var existingTag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == createTagDto.Name);
            if (existingTag != null)
            {
                return Conflict(ApiResponseDto<TagDto>.ErrorResult("Тег з такою назвою вже існує"));
            }

            // Генерація slug з назви, якщо не вказаний
            var slug = createTagDto.Slug ?? GenerateSlug(createTagDto.Name);

            // Перевірка на унікальність slug
            if (!string.IsNullOrEmpty(slug))
            {
                var existingSlug = await _context.Tags.FirstOrDefaultAsync(t => t.Slug == slug);
                if (existingSlug != null)
                {
                    return Conflict(ApiResponseDto<TagDto>.ErrorResult("Тег з таким slug вже існує"));
                }
            }

            var tag = new Tag
            {
                Name = createTagDto.Name,
                Slug = slug,
                Description = createTagDto.Description,
                Color = createTagDto.Color,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            var tagDto = new TagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = tag.Slug,
                Description = tag.Description,
                Color = tag.Color,
                CreatedAt = tag.CreatedAt,
                IsActive = tag.IsActive,
                PostsCount = 0
            };

            _logger.LogInformation("Створено новий тег з ID {TagId}", tag.Id);
            return CreatedAtAction(nameof(GetTag), new { id = tag.Id },
                ApiResponseDto<TagDto>.SuccessResult(tagDto, "Тег успішно створений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при створенні тегу");
            return BadRequest(ApiResponseDto<TagDto>.ErrorResult("Помилка при створенні тегу"));
        }
    }

    /// <summary>
    /// Оновити тег
    /// </summary>
    /// <param name="id">Ідентифікатор тегу</param>
    /// <param name="updateTagDto">Дані для оновлення</param>
    /// <returns>Оновлений тег</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<TagDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponseDto<TagDto>>> UpdateTag(int id, [FromBody] UpdateTagDto updateTagDto)
    {
        try
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
            {
                return NotFound(ApiResponseDto<TagDto>.ErrorResult("Тег не знайдено"));
            }

            // Перевірка унікальності назви (якщо змінюється)
            if (!string.IsNullOrEmpty(updateTagDto.Name) && updateTagDto.Name != tag.Name)
            {
                var existingTag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == updateTagDto.Name && t.Id != id);
                if (existingTag != null)
                {
                    return Conflict(ApiResponseDto<TagDto>.ErrorResult("Тег з такою назвою вже існує"));
                }
                tag.Name = updateTagDto.Name;
            }

            // Перевірка унікальності slug (якщо змінюється)
            if (!string.IsNullOrEmpty(updateTagDto.Slug) && updateTagDto.Slug != tag.Slug)
            {
                var existingSlug = await _context.Tags.FirstOrDefaultAsync(t => t.Slug == updateTagDto.Slug && t.Id != id);
                if (existingSlug != null)
                {
                    return Conflict(ApiResponseDto<TagDto>.ErrorResult("Тег з таким slug вже існує"));
                }
                tag.Slug = updateTagDto.Slug;
            }

            // Оновлення полів
            if (updateTagDto.Description != null)
                tag.Description = updateTagDto.Description;

            if (!string.IsNullOrEmpty(updateTagDto.Color))
                tag.Color = updateTagDto.Color;

            if (updateTagDto.IsActive.HasValue)
                tag.IsActive = updateTagDto.IsActive.Value;

            await _context.SaveChangesAsync();

            var tagDto = new TagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = tag.Slug,
                Description = tag.Description,
                Color = tag.Color,
                CreatedAt = tag.CreatedAt,
                IsActive = tag.IsActive,
                PostsCount = await _context.Posts.CountAsync(p => p.Tags.Any(t => t.Id == tag.Id))
            };

            _logger.LogInformation("Оновлено тег з ID {TagId}", id);
            return Ok(ApiResponseDto<TagDto>.SuccessResult(tagDto, "Тег успішно оновлений"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні тегу з ID {TagId}", id);
            return BadRequest(ApiResponseDto<TagDto>.ErrorResult("Помилка при оновленні тегу"));
        }
    }

    /// <summary>
    /// Видалити тег
    /// </summary>
    /// <param name="id">Ідентифікатор тегу</param>
    /// <returns>Результат операції видалення</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResponseDto<object>>> DeleteTag(int id)
    {
        try
        {
            var tag = await _context.Tags.Include(t => t.Posts).FirstOrDefaultAsync(t => t.Id == id);
            if (tag == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResult("Тег не знайдено"));
            }

            // Перевірка чи використовується тег в постах
            if (tag.Posts.Any())
            {
                // Замість видалення, деактивуємо тег
                tag.IsActive = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Деактивовано тег з ID {TagId} (використовується в постах)", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Тег деактивований (використовується в постах)"));
            }
            else
            {
                // Повне видалення тегу, який не використовується
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Видалено тег з ID {TagId}", id);
                return Ok(ApiResponseDto<object>.SuccessResult(new object(), "Тег успішно видалений"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні тегу з ID {TagId}", id);
            return BadRequest(ApiResponseDto<object>.ErrorResult("Помилка при видаленні тегу"));
        }
    }

    /// <summary>
    /// Допоміжний метод для генерації slug з назви
    /// </summary>
    /// <param name="name">Назва тегу</param>
    /// <returns>Згенерований slug</returns>
    private static string GenerateSlug(string name)
    {
        return name.ToLowerInvariant()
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
