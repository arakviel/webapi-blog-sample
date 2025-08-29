using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для пагінації запитів
/// </summary>
public class PaginationDto
{
    /// <summary>
    /// Номер сторінки (починається з 1)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Номер сторінки має бути більше 0")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Кількість елементів на сторінці
    /// </summary>
    [Range(1, 100, ErrorMessage = "Розмір сторінки має бути від 1 до 100")]
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Поле для сортування
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Напрямок сортування (asc/desc)
    /// </summary>
    public string SortDirection { get; set; } = "desc";

    /// <summary>
    /// Пошуковий запит
    /// </summary>
    public string? Search { get; set; }
}

/// <summary>
/// Загальний DTO для пагінованих відповідей
/// </summary>
/// <typeparam name="T">Тип даних у списку</typeparam>
public class PagedResultDto<T>
{
    /// <summary>
    /// Список елементів на поточній сторінці
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// Поточна сторінка
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Розмір сторінки
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Загальна кількість елементів
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Загальна кількість сторінок
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Чи є попередня сторінка
    /// </summary>
    public bool HasPrevious { get; set; }

    /// <summary>
    /// Чи є наступна сторінка
    /// </summary>
    public bool HasNext { get; set; }
}

/// <summary>
/// DTO для стандартної відповіді API
/// </summary>
/// <typeparam name="T">Тип даних у відповіді</typeparam>
public class ApiResponseDto<T>
{
    /// <summary>
    /// Чи успішна операція
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Повідомлення про результат операції
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Дані відповіді
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Список помилок (якщо є)
    /// </summary>
    public List<string>? Errors { get; set; }

    /// <summary>
    /// Час виконання запиту
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Створити успішну відповідь
    /// </summary>
    public static ApiResponseDto<T> SuccessResult(T data, string? message = null)
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>
    /// Створити відповідь з помилкою
    /// </summary>
    public static ApiResponseDto<T> ErrorResult(string message, List<string>? errors = null)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}

/// <summary>
/// DTO для фільтрації постів
/// </summary>
public class PostFilterDto : PaginationDto
{
    /// <summary>
    /// Фільтр за автором
    /// </summary>
    public int? AuthorId { get; set; }

    /// <summary>
    /// Фільтр за тегом
    /// </summary>
    public int? TagId { get; set; }

    /// <summary>
    /// Фільтр за статусом публікації
    /// </summary>
    public bool? IsPublished { get; set; }

    /// <summary>
    /// Фільтр за датою створення (від)
    /// </summary>
    public DateTime? CreatedFrom { get; set; }

    /// <summary>
    /// Фільтр за датою створення (до)
    /// </summary>
    public DateTime? CreatedTo { get; set; }
}

/// <summary>
/// DTO для фільтрації коментарів
/// </summary>
public class CommentFilterDto : PaginationDto
{
    /// <summary>
    /// Фільтр за постом
    /// </summary>
    public int? PostId { get; set; }

    /// <summary>
    /// Фільтр за автором
    /// </summary>
    public int? AuthorId { get; set; }

    /// <summary>
    /// Фільтр за статусом схвалення
    /// </summary>
    public bool? IsApproved { get; set; }

    /// <summary>
    /// Фільтр за батьківським коментарем
    /// </summary>
    public int? ParentCommentId { get; set; }
}
