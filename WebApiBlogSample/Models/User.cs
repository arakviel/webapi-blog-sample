using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiBlogSample.Models;

/// <summary>
/// Модель користувача блогу
/// Представляє основну інформацію про користувача системи
/// </summary>
public class User
{
    /// <summary>
    /// Унікальний ідентифікатор користувача
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Ім'я користувача (логін)
    /// Має бути унікальним в системі
    /// </summary>
    [Required]
    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Електронна пошта користувача
    /// Використовується для зв'язку та автентифікації
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    [StringLength(100)]
    public string? FullName { get; set; }

    /// <summary>
    /// Біографія або опис користувача
    /// </summary>
    [StringLength(500)]
    public string? Bio { get; set; }

    /// <summary>
    /// Дата створення акаунту
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата останнього оновлення профілю
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Чи активний користувач
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Навігаційні властивості для зв'язків з іншими сутностями

    /// <summary>
    /// Колекція постів, створених цим користувачем
    /// </summary>
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    /// <summary>
    /// Колекція коментарів, залишених цим користувачем
    /// </summary>
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    /// <summary>
    /// Колекція лайків, поставлених цим користувачем
    /// </summary>
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
}
