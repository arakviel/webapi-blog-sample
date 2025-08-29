using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiBlogSample.Models;

/// <summary>
/// Модель лайка
/// Представляє вподобання користувача до поста або коментаря
/// </summary>
public class Like
{
    /// <summary>
    /// Унікальний ідентифікатор лайка
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Дата створення лайка
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Зовнішні ключі

    /// <summary>
    /// Ідентифікатор користувача, який поставив лайк
    /// </summary>
    [Required]
    public int UserId { get; set; }

    /// <summary>
    /// Ідентифікатор поста, якому поставлений лайк
    /// Null, якщо лайк поставлений коментарю
    /// </summary>
    public int? PostId { get; set; }

    /// <summary>
    /// Ідентифікатор коментаря, якому поставлений лайк
    /// Null, якщо лайк поставлений посту
    /// </summary>
    public int? CommentId { get; set; }

    // Навігаційні властивості

    /// <summary>
    /// Користувач, який поставив лайк
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// Пост, якому поставлений лайк (якщо застосовно)
    /// </summary>
    [ForeignKey(nameof(PostId))]
    public virtual Post? Post { get; set; }

    /// <summary>
    /// Коментар, якому поставлений лайк (якщо застосовно)
    /// </summary>
    [ForeignKey(nameof(CommentId))]
    public virtual Comment? Comment { get; set; }
}
