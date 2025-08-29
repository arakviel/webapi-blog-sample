using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для створення лайка
/// </summary>
public class CreateLikeDto
{
    /// <summary>
    /// Ідентифікатор поста (якщо лайк для поста)
    /// </summary>
    public int? PostId { get; set; }

    /// <summary>
    /// Ідентифікатор коментаря (якщо лайк для коментаря)
    /// </summary>
    public int? CommentId { get; set; }
}

/// <summary>
/// DTO для відображення лайка
/// </summary>
public class LikeDto
{
    /// <summary>
    /// Ідентифікатор лайка
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата створення лайка
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Ідентифікатор поста (якщо застосовно)
    /// </summary>
    public int? PostId { get; set; }

    /// <summary>
    /// Ідентифікатор коментаря (якщо застосовно)
    /// </summary>
    public int? CommentId { get; set; }

    /// <summary>
    /// Користувач, який поставив лайк
    /// </summary>
    public UserSummaryDto User { get; set; } = null!;
}
