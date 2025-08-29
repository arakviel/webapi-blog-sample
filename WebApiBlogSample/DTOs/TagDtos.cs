using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для створення нового тегу
/// </summary>
public class CreateTagDto
{
    /// <summary>
    /// Назва тегу
    /// </summary>
    [Required(ErrorMessage = "Назва тегу є обов'язковою")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Назва тегу має бути від 2 до 50 символів")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор тегу
    /// </summary>
    [StringLength(60, ErrorMessage = "Slug не може перевищувати 60 символів")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug може містити тільки малі літери, цифри та дефіси")]
    public string? Slug { get; set; }

    /// <summary>
    /// Опис тегу
    /// </summary>
    [StringLength(200, ErrorMessage = "Опис не може перевищувати 200 символів")]
    public string? Description { get; set; }

    /// <summary>
    /// Колір тегу (HEX код)
    /// </summary>
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Колір має бути у форматі HEX (#RRGGBB або #RGB)")]
    public string? Color { get; set; }
}

/// <summary>
/// DTO для оновлення тегу
/// </summary>
public class UpdateTagDto
{
    /// <summary>
    /// Назва тегу
    /// </summary>
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Назва тегу має бути від 2 до 50 символів")]
    public string? Name { get; set; }

    /// <summary>
    /// URL-дружній ідентифікатор тегу
    /// </summary>
    [StringLength(60, ErrorMessage = "Slug не може перевищувати 60 символів")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug може містити тільки малі літери, цифри та дефіси")]
    public string? Slug { get; set; }

    /// <summary>
    /// Опис тегу
    /// </summary>
    [StringLength(200, ErrorMessage = "Опис не може перевищувати 200 символів")]
    public string? Description { get; set; }

    /// <summary>
    /// Колір тегу (HEX код)
    /// </summary>
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Колір має бути у форматі HEX (#RRGGBB або #RGB)")]
    public string? Color { get; set; }

    /// <summary>
    /// Чи активний тег
    /// </summary>
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO для відображення тегу
/// </summary>
public class TagDto
{
    /// <summary>
    /// Ідентифікатор тегу
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Назва тегу
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор тегу
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// Опис тегу
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Колір тегу
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Чи активний тег
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Кількість постів з цим тегом
    /// </summary>
    public int PostsCount { get; set; }
}
