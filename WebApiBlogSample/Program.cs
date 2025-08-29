using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WebApiBlogSample.Data;

var builder = WebApplication.CreateBuilder(args);

// Налаштування логування
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Додавання сервісів до контейнера
builder.Services.AddControllers();

// Налаштування Entity Framework з SQLite
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ??
                     "Data Source=blog.db"));

// Налаштування OpenAPI/Swagger
builder.Services.AddOpenApi();

// Налаштування Scalar для документації API
builder.Services.AddEndpointsApiExplorer();

// Налаштування CORS (для розробки)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Налаштування pipeline обробки запитів
if (app.Environment.IsDevelopment())
{
    // Увімкнення OpenAPI в режимі розробки
    app.MapOpenApi();

    // Налаштування Scalar UI для документації API
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Blog API Documentation")
            .WithTheme(ScalarTheme.Purple)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });

    // Увімкнення детальних помилок
    app.UseDeveloperExceptionPage();
}

// Middleware для обробки запитів
app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Маршрутизація контролерів
app.MapControllers();

// Автоматичне застосування міграцій при запуску (тільки для розробки)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

    try
    {
        // Створення бази даних та застосування міграцій
        await context.Database.EnsureCreatedAsync();

        // Додавання початкових даних (seed data)
        await SeedDataAsync(context);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Помилка при ініціалізації бази даних");
    }
}

app.Run();

/// <summary>
/// Метод для додавання початкових даних до бази
/// </summary>
/// <param name="context">Контекст бази даних</param>
static async Task SeedDataAsync(BlogDbContext context)
{
    // Перевірка чи вже є дані в базі
    if (await context.Users.AnyAsync())
        return;

    // Створення початкових користувачів
    var users = new[]
    {
        new WebApiBlogSample.Models.User
        {
            Username = "admin",
            Email = "admin@blog.com",
            FullName = "Адміністратор",
            Bio = "Головний адміністратор блогу",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        },
        new WebApiBlogSample.Models.User
        {
            Username = "author1",
            Email = "author1@blog.com",
            FullName = "Перший Автор",
            Bio = "Досвідчений автор технічних статей",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        }
    };

    context.Users.AddRange(users);
    await context.SaveChangesAsync();

    // Створення початкових тегів
    var tags = new[]
    {
        new WebApiBlogSample.Models.Tag
        {
            Name = "ASP.NET Core",
            Slug = "aspnet-core",
            Description = "Статті про ASP.NET Core",
            Color = "#512BD4",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        },
        new WebApiBlogSample.Models.Tag
        {
            Name = "Entity Framework",
            Slug = "entity-framework",
            Description = "Статті про Entity Framework",
            Color = "#FF6B35",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        },
        new WebApiBlogSample.Models.Tag
        {
            Name = "Web API",
            Slug = "web-api",
            Description = "Статті про Web API",
            Color = "#4CAF50",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        }
    };

    context.Tags.AddRange(tags);
    await context.SaveChangesAsync();

    // Створення початкового поста
    var post = new WebApiBlogSample.Models.Post
    {
        Title = "Ласкаво просимо до нашого блогу!",
        Summary = "Перший пост у нашому новому блозі на ASP.NET Core",
        Content = "Це перший пост у нашому блозі. Тут ви знайдете цікаві статті про розробку на .NET, ASP.NET Core, Entity Framework та багато іншого.",
        Slug = "welcome-to-our-blog",
        IsPublished = true,
        AuthorId = users[0].Id,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
        PublishedAt = DateTime.UtcNow,
        ViewCount = 0
    };

    context.Posts.Add(post);
    await context.SaveChangesAsync();

    // Прив'язка тегів до поста
    post.Tags.Add(tags[0]); // ASP.NET Core
    post.Tags.Add(tags[2]); // Web API
    await context.SaveChangesAsync();
}