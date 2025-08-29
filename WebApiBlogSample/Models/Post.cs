using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiBlogSample.Models;

/// <summary>
/// Модель поста блогу
/// Представляє основну публікацію в блозі
/// </summary>
public class Post
{
    /// <summary>
    /// Унікальний ідентифікатор поста
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Заголовок поста
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Короткий опис або анотація поста
    /// Використовується для попереднього перегляду
    /// </summary>
    [StringLength(500)]
    public string? Summary { get; set; }

    /// <summary>
    /// Повний текст поста
    /// </summary>
    [Required]
    [Column(TypeName = "TEXT")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор поста (slug)
    /// Використовується в URL для SEO
    /// </summary>
    [StringLength(250)]
    [Column(TypeName = "varchar(250)")]
    public string? Slug { get; set; }

    /// <summary>
    /// Чи опублікований пост
    /// </summary>
    public bool IsPublished { get; set; } = false;

    /// <summary>
    /// Дата створення поста
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата останнього оновлення поста
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата публікації поста
    /// Може відрізнятися від дати створення
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// Кількість переглядів поста
    /// </summary>
    public int ViewCount { get; set; } = 0;

    // Зовнішні ключі

    /// <summary>
    /// Ідентифікатор автора поста
    /// </summary>
    [Required]
    public int AuthorId { get; set; }

    // Навігаційні властивості

    /// <summary>
    /// Автор поста
    /// </summary>
    [ForeignKey(nameof(AuthorId))]
    public virtual User Author { get; set; } = null!;

    /// <summary>
    /// Колекція коментарів до цього поста
    /// </summary>
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    /// <summary>
    /// Колекція лайків цього поста
    /// </summary>
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    /// <summary>
    /// Колекція тегів, пов'язаних з цим постом
    /// Many-to-Many зв'язок через проміжну таблицю
    /// </summary>
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
