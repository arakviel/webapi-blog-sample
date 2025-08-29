using Microsoft.EntityFrameworkCore;
using WebApiBlogSample.Models;

namespace WebApiBlogSample.Data;

/// <summary>
/// Контекст бази даних для блогу
/// Налаштовує зв'язки між сутностями та конфігурацію бази даних
/// </summary>
public class BlogDbContext : DbContext
{
    /// <summary>
    /// Конструктор контексту бази даних
    /// </summary>
    /// <param name="options">Опції конфігурації DbContext</param>
    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options)
    {
    }

    // DbSet властивості для кожної сутності

    /// <summary>
    /// Таблиця користувачів
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// Таблиця постів
    /// </summary>
    public DbSet<Post> Posts { get; set; }

    /// <summary>
    /// Таблиця коментарів
    /// </summary>
    public DbSet<Comment> Comments { get; set; }

    /// <summary>
    /// Таблиця лайків
    /// </summary>
    public DbSet<Like> Likes { get; set; }

    /// <summary>
    /// Таблиця тегів
    /// </summary>
    public DbSet<Tag> Tags { get; set; }

    /// <summary>
    /// Конфігурація моделей та зв'язків
    /// </summary>
    /// <param name="modelBuilder">Будівельник моделі</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Конфігурація сутності User
        ConfigureUser(modelBuilder);

        // Конфігурація сутності Post
        ConfigurePost(modelBuilder);

        // Конфігурація сутності Comment
        ConfigureComment(modelBuilder);

        // Конфігурація сутності Like
        ConfigureLike(modelBuilder);

        // Конфігурація сутності Tag
        ConfigureTag(modelBuilder);

        // Конфігурація Many-to-Many зв'язку Post-Tag
        ConfigurePostTag(modelBuilder);
    }

    /// <summary>
    /// Конфігурація сутності User
    /// </summary>
    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            // Унікальні індекси
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            // Налаштування властивостей
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(u => u.UpdatedAt).HasDefaultValueSql("datetime('now')");
        });
    }

    /// <summary>
    /// Конфігурація сутності Post
    /// </summary>
    private static void ConfigurePost(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>(entity =>
        {
            // Індекси для оптимізації запитів
            entity.HasIndex(p => p.Slug).IsUnique();
            entity.HasIndex(p => p.IsPublished);
            entity.HasIndex(p => p.CreatedAt);
            entity.HasIndex(p => p.PublishedAt);

            // Налаштування властивостей
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(p => p.UpdatedAt).HasDefaultValueSql("datetime('now')");

            // Зв'язок з User (Author)
            entity.HasOne(p => p.Author)
                  .WithMany(u => u.Posts)
                  .HasForeignKey(p => p.AuthorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Конфігурація сутності Comment
    /// </summary>
    private static void ConfigureComment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            // Індекси для оптимізації запитів
            entity.HasIndex(c => c.PostId);
            entity.HasIndex(c => c.AuthorId);
            entity.HasIndex(c => c.CreatedAt);
            entity.HasIndex(c => c.ParentCommentId);

            // Налаштування властивостей
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(c => c.UpdatedAt).HasDefaultValueSql("datetime('now')");

            // Зв'язок з Post
            entity.HasOne(c => c.Post)
                  .WithMany(p => p.Comments)
                  .HasForeignKey(c => c.PostId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Зв'язок з User (Author)
            entity.HasOne(c => c.Author)
                  .WithMany(u => u.Comments)
                  .HasForeignKey(c => c.AuthorId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Самозв'язок для вкладених коментарів
            entity.HasOne(c => c.ParentComment)
                  .WithMany(c => c.Replies)
                  .HasForeignKey(c => c.ParentCommentId)
                  .OnDelete(DeleteBehavior.Restrict); // Не видаляти дочірні коментарі при видаленні батьківського
        });
    }

    /// <summary>
    /// Конфігурація сутності Like
    /// </summary>
    private static void ConfigureLike(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Like>(entity =>
        {
            // Індекси для оптимізації запитів
            entity.HasIndex(l => l.UserId);
            entity.HasIndex(l => l.PostId);
            entity.HasIndex(l => l.CommentId);
            entity.HasIndex(l => l.CreatedAt);

            // Композитні індекси для унікальності лайків
            entity.HasIndex(l => new { l.UserId, l.PostId })
                  .IsUnique()
                  .HasFilter("PostId IS NOT NULL"); // Один користувач може лайкнути пост тільки один раз

            entity.HasIndex(l => new { l.UserId, l.CommentId })
                  .IsUnique()
                  .HasFilter("CommentId IS NOT NULL"); // Один користувач може лайкнути коментар тільки один раз

            // Налаштування властивостей
            entity.Property(l => l.CreatedAt).HasDefaultValueSql("datetime('now')");

            // Зв'язок з User
            entity.HasOne(l => l.User)
                  .WithMany(u => u.Likes)
                  .HasForeignKey(l => l.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Зв'язок з Post (опціональний)
            entity.HasOne(l => l.Post)
                  .WithMany(p => p.Likes)
                  .HasForeignKey(l => l.PostId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Зв'язок з Comment (опціональний)
            entity.HasOne(l => l.Comment)
                  .WithMany(c => c.Likes)
                  .HasForeignKey(l => l.CommentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Конфігурація сутності Tag
    /// </summary>
    private static void ConfigureTag(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tag>(entity =>
        {
            // Унікальні індекси
            entity.HasIndex(t => t.Name).IsUnique();
            entity.HasIndex(t => t.Slug).IsUnique();

            // Налаштування властивостей
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("datetime('now')");
        });
    }

    /// <summary>
    /// Конфігурація Many-to-Many зв'язку між Post та Tag
    /// </summary>
    private static void ConfigurePostTag(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>()
            .HasMany(p => p.Tags)
            .WithMany(t => t.Posts)
            .UsingEntity<Dictionary<string, object>>(
                "PostTags", // Назва проміжної таблиці
                j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId").OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne<Post>().WithMany().HasForeignKey("PostId").OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("PostId", "TagId"); // Композитний первинний ключ
                    j.HasIndex("PostId");
                    j.HasIndex("TagId");
                });
    }
}
