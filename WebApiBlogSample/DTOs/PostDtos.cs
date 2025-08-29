using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для створення нового поста
/// </summary>
public class CreatePostDto
{
    /// <summary>
    /// Заголовок поста
    /// </summary>
    [Required(ErrorMessage = "Заголовок є обов'язковим")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Заголовок має бути від 5 до 200 символів")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Короткий опис поста
    /// </summary>
    [StringLength(500, ErrorMessage = "Короткий опис не може перевищувати 500 символів")]
    public string? Summary { get; set; }

    /// <summary>
    /// Повний текст поста
    /// </summary>
    [Required(ErrorMessage = "Контент є обов'язковим")]
    [MinLength(10, ErrorMessage = "Контент має містити принаймні 10 символів")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор (slug)
    /// </summary>
    [StringLength(250, ErrorMessage = "Slug не може перевищувати 250 символів")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug може містити тільки малі літери, цифри та дефіси")]
    public string? Slug { get; set; }

    /// <summary>
    /// Чи опублікований пост
    /// </summary>
    public bool IsPublished { get; set; } = false;

    /// <summary>
    /// Ідентифікатор автора поста
    /// </summary>
    [Required(ErrorMessage = "Ідентифікатор автора є обов'язковим")]
    public int AuthorId { get; set; }

    /// <summary>
    /// Ідентифікатори тегів
    /// </summary>
    public List<int> TagIds { get; set; } = new();
}

/// <summary>
/// DTO для оновлення поста
/// </summary>
public class UpdatePostDto
{
    /// <summary>
    /// Заголовок поста
    /// </summary>
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Заголовок має бути від 5 до 200 символів")]
    public string? Title { get; set; }

    /// <summary>
    /// Короткий опис поста
    /// </summary>
    [StringLength(500, ErrorMessage = "Короткий опис не може перевищувати 500 символів")]
    public string? Summary { get; set; }

    /// <summary>
    /// Повний текст поста
    /// </summary>
    [MinLength(10, ErrorMessage = "Контент має містити принаймні 10 символів")]
    public string? Content { get; set; }

    /// <summary>
    /// URL-дружній ідентифікатор (slug)
    /// </summary>
    [StringLength(250, ErrorMessage = "Slug не може перевищувати 250 символів")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug може містити тільки малі літери, цифри та дефіси")]
    public string? Slug { get; set; }

    /// <summary>
    /// Чи опублікований пост
    /// </summary>
    public bool? IsPublished { get; set; }

    /// <summary>
    /// Ідентифікатори тегів
    /// </summary>
    public List<int>? TagIds { get; set; }
}

/// <summary>
/// DTO для відображення поста
/// </summary>
public class PostDto
{
    /// <summary>
    /// Ідентифікатор поста
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Заголовок поста
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Короткий опис поста
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Повний текст поста
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// Чи опублікований пост
    /// </summary>
    public bool IsPublished { get; set; }

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Дата публікації
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// Кількість переглядів
    /// </summary>
    public int ViewCount { get; set; }

    /// <summary>
    /// Автор поста
    /// </summary>
    public UserSummaryDto Author { get; set; } = null!;

    /// <summary>
    /// Теги поста
    /// </summary>
    public List<TagDto> Tags { get; set; } = new();

    /// <summary>
    /// Кількість коментарів
    /// </summary>
    public int CommentsCount { get; set; }

    /// <summary>
    /// Кількість лайків
    /// </summary>
    public int LikesCount { get; set; }
}

/// <summary>
/// DTO для короткого відображення поста (для списків)
/// </summary>
public class PostSummaryDto
{
    /// <summary>
    /// Ідентифікатор поста
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Заголовок поста
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Короткий опис поста
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// URL-дружній ідентифікатор
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// Чи опублікований пост
    /// </summary>
    public bool IsPublished { get; set; }

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата публікації
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// Кількість переглядів
    /// </summary>
    public int ViewCount { get; set; }

    /// <summary>
    /// Автор поста
    /// </summary>
    public UserSummaryDto Author { get; set; } = null!;

    /// <summary>
    /// Теги поста
    /// </summary>
    public List<TagDto> Tags { get; set; } = new();

    /// <summary>
    /// Кількість коментарів
    /// </summary>
    public int CommentsCount { get; set; }

    /// <summary>
    /// Кількість лайків
    /// </summary>
    public int LikesCount { get; set; }
}
