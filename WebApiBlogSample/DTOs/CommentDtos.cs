using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для створення нового коментаря
/// </summary>
public class CreateCommentDto
{
    /// <summary>
    /// Текст коментаря
    /// </summary>
    [Required(ErrorMessage = "Текст коментаря є обов'язковим")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Коментар має бути від 1 до 1000 символів")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Ідентифікатор поста, до якого належить коментар
    /// </summary>
    [Required(ErrorMessage = "Ідентифікатор поста є обов'язковим")]
    public int PostId { get; set; }

    /// <summary>
    /// Ідентифікатор автора коментаря
    /// </summary>
    [Required(ErrorMessage = "Ідентифікатор автора є обов'язковим")]
    public int AuthorId { get; set; }

    /// <summary>
    /// Ідентифікатор батьківського коментаря (для відповідей)
    /// </summary>
    public int? ParentCommentId { get; set; }
}

/// <summary>
/// DTO для оновлення коментаря
/// </summary>
public class UpdateCommentDto
{
    /// <summary>
    /// Текст коментаря
    /// </summary>
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Коментар має бути від 1 до 1000 символів")]
    public string? Content { get; set; }

    /// <summary>
    /// Чи схвалений коментар
    /// </summary>
    public bool? IsApproved { get; set; }
}

/// <summary>
/// DTO для відображення коментаря
/// </summary>
public class CommentDto
{
    /// <summary>
    /// Ідентифікатор коментаря
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Текст коментаря
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Чи схвалений коментар
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Ідентифікатор поста
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// Ідентифікатор батьківського коментаря
    /// </summary>
    public int? ParentCommentId { get; set; }

    /// <summary>
    /// Автор коментаря
    /// </summary>
    public UserSummaryDto Author { get; set; } = null!;

    /// <summary>
    /// Дочірні коментарі (відповіді)
    /// </summary>
    public List<CommentDto> Replies { get; set; } = new();

    /// <summary>
    /// Кількість лайків
    /// </summary>
    public int LikesCount { get; set; }
}

/// <summary>
/// DTO для короткого відображення коментаря (без вкладених відповідей)
/// </summary>
public class CommentSummaryDto
{
    /// <summary>
    /// Ідентифікатор коментаря
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Текст коментаря
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Чи схвалений коментар
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Ідентифікатор поста
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// Ідентифікатор батьківського коментаря
    /// </summary>
    public int? ParentCommentId { get; set; }

    /// <summary>
    /// Автор коментаря
    /// </summary>
    public UserSummaryDto Author { get; set; } = null!;

    /// <summary>
    /// Кількість відповідей
    /// </summary>
    public int RepliesCount { get; set; }

    /// <summary>
    /// Кількість лайків
    /// </summary>
    public int LikesCount { get; set; }
}
