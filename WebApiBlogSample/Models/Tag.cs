using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiBlogSample.Models;

/// <summary>
/// Модель тегу
/// Представляє категорію або мітку для класифікації постів
/// </summary>
public class Tag
{
    /// <summary>
    /// Унікальний ідентифікатор тегу
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Назва тегу
    /// Має бути унікальною в системі
    /// </summary>
    [Required]
    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// URL-дружній ідентифікатор тегу (slug)
    /// Використовується в URL для фільтрації постів за тегом
    /// </summary>
    [StringLength(60)]
    [Column(TypeName = "varchar(60)")]
    public string? Slug { get; set; }

    /// <summary>
    /// Опис тегу
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// Колір тегу для відображення в UI (HEX код)
    /// </summary>
    [StringLength(7)]
    [Column(TypeName = "varchar(7)")]
    public string? Color { get; set; }

    /// <summary>
    /// Дата створення тегу
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Чи активний тег
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Навігаційні властивості

    /// <summary>
    /// Колекція постів, пов'язаних з цим тегом
    /// Many-to-Many зв'язок через проміжну таблицю
    /// </summary>
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}
