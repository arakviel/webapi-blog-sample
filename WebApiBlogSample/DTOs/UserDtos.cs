using System.ComponentModel.DataAnnotations;

namespace WebApiBlogSample.DTOs;

/// <summary>
/// DTO для створення нового користувача
/// </summary>
public class CreateUserDto
{
    /// <summary>
    /// Ім'я користувача (логін)
    /// </summary>
    [Required(ErrorMessage = "Ім'я користувача є обов'язковим")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Ім'я користувача має бути від 3 до 50 символів")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Електронна пошта
    /// </summary>
    [Required(ErrorMessage = "Електронна пошта є обов'язковою")]
    [EmailAddress(ErrorMessage = "Некоректний формат електронної пошти")]
    [StringLength(100, ErrorMessage = "Електронна пошта не може перевищувати 100 символів")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    [StringLength(100, ErrorMessage = "Повне ім'я не може перевищувати 100 символів")]
    public string? FullName { get; set; }

    /// <summary>
    /// Біографія користувача
    /// </summary>
    [StringLength(500, ErrorMessage = "Біографія не може перевищувати 500 символів")]
    public string? Bio { get; set; }
}

/// <summary>
/// DTO для оновлення користувача
/// </summary>
public class UpdateUserDto
{
    /// <summary>
    /// Електронна пошта
    /// </summary>
    [EmailAddress(ErrorMessage = "Некоректний формат електронної пошти")]
    [StringLength(100, ErrorMessage = "Електронна пошта не може перевищувати 100 символів")]
    public string? Email { get; set; }

    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    [StringLength(100, ErrorMessage = "Повне ім'я не може перевищувати 100 символів")]
    public string? FullName { get; set; }

    /// <summary>
    /// Біографія користувача
    /// </summary>
    [StringLength(500, ErrorMessage = "Біографія не може перевищувати 500 символів")]
    public string? Bio { get; set; }

    /// <summary>
    /// Чи активний користувач
    /// </summary>
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO для відображення користувача
/// </summary>
public class UserDto
{
    /// <summary>
    /// Ідентифікатор користувача
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ім'я користувача
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Електронна пошта
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// Біографія користувача
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Дата створення акаунту
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Чи активний користувач
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Кількість постів користувача
    /// </summary>
    public int PostsCount { get; set; }

    /// <summary>
    /// Кількість коментарів користувача
    /// </summary>
    public int CommentsCount { get; set; }
}

/// <summary>
/// DTO для короткого відображення користувача (для списків)
/// </summary>
public class UserSummaryDto
{
    /// <summary>
    /// Ідентифікатор користувача
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ім'я користувача
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    public string? FullName { get; set; }
}
