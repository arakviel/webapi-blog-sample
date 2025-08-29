using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiBlogSample.Models;

/// <summary>
/// Модель коментаря до поста
/// Представляє коментар користувача до конкретного поста
/// </summary>
public class Comment
{
    /// <summary>
    /// Унікальний ідентифікатор коментаря
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Текст коментаря
    /// </summary>
    [Required]
    [StringLength(1000)]
    [Column(TypeName = "TEXT")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Дата створення коментаря
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата останнього оновлення коментаря
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Чи схвалений коментар модератором
    /// Використовується для модерації контенту
    /// </summary>
    public bool IsApproved { get; set; } = true;

    // Зовнішні ключі

    /// <summary>
    /// Ідентифікатор поста, до якого належить коментар
    /// </summary>
    [Required]
    public int PostId { get; set; }

    /// <summary>
    /// Ідентифікатор автора коментаря
    /// </summary>
    [Required]
    public int AuthorId { get; set; }

    /// <summary>
    /// Ідентифікатор батьківського коментаря (для вкладених коментарів)
    /// Null, якщо це коментар верхнього рівня
    /// </summary>
    public int? ParentCommentId { get; set; }

    // Навігаційні властивості

    /// <summary>
    /// Пост, до якого належить коментар
    /// </summary>
    [ForeignKey(nameof(PostId))]
    public virtual Post Post { get; set; } = null!;

    /// <summary>
    /// Автор коментаря
    /// </summary>
    [ForeignKey(nameof(AuthorId))]
    public virtual User Author { get; set; } = null!;

    /// <summary>
    /// Батьківський коментар (для вкладених коментарів)
    /// </summary>
    [ForeignKey(nameof(ParentCommentId))]
    public virtual Comment? ParentComment { get; set; }

    /// <summary>
    /// Колекція дочірніх коментарів (відповіді на цей коментар)
    /// </summary>
    public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();

    /// <summary>
    /// Колекція лайків цього коментаря
    /// </summary>
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
}
