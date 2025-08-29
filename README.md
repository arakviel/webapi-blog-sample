# WebApiBlogSample - Класичний блог на ASP.NET Core Web API

Це навчальний проект, що демонструє створення повноцінного REST API для блогу з використанням ASP.NET Core, Entity Framework Core, SQLite та Scalar документації.

## 🚀 Особливості проекту

- **REST API** з повним CRUD функціоналом
- **Entity Framework Core** з SQLite базою даних
- **Scalar документація** для автоматичної генерації API документації
- **Детальні коментарі** для навчання студентів
- **Міграції бази даних** для версіонування схеми
- **Початкові дані (Seed Data)** для швидкого тестування

## 📋 Сутності системи

### User (Користувач)
- Ім'я користувача, email, повне ім'я
- Біографія та статус активності
- Зв'язки з постами та коментарями

### Post (Пост)
- Заголовок, короткий опис, повний контент
- URL-дружній slug для SEO
- Статус публікації та лічильник переглядів
- Зв'язки з автором, коментарями, лайками та тегами

### Comment (Коментар)
- Текст коментаря з підтримкою вкладених відповідей
- Модерація коментарів
- Зв'язки з постом, автором та лайками

### Like (Лайк)
- Система вподобань для постів та коментарів
- Унікальність лайків (один користувач = один лайк)

### Tag (Тег)
- Категоризація постів
- Кольорове кодування тегів
- Many-to-Many зв'язок з постами

## 🛠 Технології

- **ASP.NET Core 9.0** - Web API framework
- **Entity Framework Core** - ORM для роботи з базою даних
- **SQLite** - Легка база даних для розробки
- **Scalar** - Сучасна документація API
- **C# 12** - Мова програмування

## 📦 Структура проекту

```
WebApiBlogSample/
├── Controllers/          # REST API контролери
│   ├── UsersController.cs
│   ├── PostsController.cs
│   ├── CommentsController.cs
│   ├── TagsController.cs
│   └── LikesController.cs
├── Models/              # Моделі даних
│   ├── User.cs
│   ├── Post.cs
│   ├── Comment.cs
│   ├── Like.cs
│   └── Tag.cs
├── DTOs/               # Data Transfer Objects
│   ├── UserDtos.cs
│   ├── PostDtos.cs
│   ├── CommentDtos.cs
│   ├── TagDtos.cs
│   ├── LikeDtos.cs
│   └── CommonDtos.cs
├── Data/               # Контекст бази даних
│   └── BlogDbContext.cs
└── Migrations/         # Міграції EF Core
```

## 🚀 Швидкий старт

### Передумови
- .NET 9.0 SDK
- Visual Studio 2022 або VS Code

### Запуск проекту

1. **Клонування репозиторію**
```bash
git clone <repository-url>
cd WebApiBlogSample
```

2. **Встановлення залежностей**
```bash
dotnet restore
```

3. **Запуск додатку**
```bash
dotnet run --project WebApiBlogSample
```

4. **Відкриття документації**
Перейдіть на http://localhost:5242/scalar/v1 для перегляду API документації

## 📚 API Endpoints

### Users (Користувачі)
- `GET /api/users` - Список користувачів з пагінацією
- `GET /api/users/{id}` - Отримати користувача за ID
- `POST /api/users` - Створити нового користувача
- `PUT /api/users/{id}` - Оновити користувача
- `DELETE /api/users/{id}` - Видалити/деактивувати користувача
- `GET /api/users/{id}/posts` - Пости користувача

### Posts (Пости)
- `GET /api/posts` - Список постів з фільтрацією
- `GET /api/posts/{id}` - Отримати пост за ID
- `GET /api/posts/by-slug/{slug}` - Отримати пост за slug
- `POST /api/posts` - Створити новий пост
- `PUT /api/posts/{id}` - Оновити пост
- `DELETE /api/posts/{id}` - Видалити пост

### Comments (Коментарі)
- `GET /api/comments` - Список коментарів з фільтрацією
- `GET /api/comments/{id}` - Отримати коментар за ID
- `POST /api/comments` - Створити новий коментар
- `PUT /api/comments/{id}` - Оновити коментар
- `DELETE /api/comments/{id}` - Видалити коментар

### Tags (Теги)
- `GET /api/tags` - Список тегів
- `GET /api/tags/{id}` - Отримати тег за ID
- `POST /api/tags` - Створити новий тег
- `PUT /api/tags/{id}` - Оновити тег
- `DELETE /api/tags/{id}` - Видалити/деактивувати тег

### Likes (Лайки)
- `POST /api/likes` - Поставити/зняти лайк
- `GET /api/likes/{id}` - Отримати лайк за ID
- `GET /api/likes/post/{postId}` - Лайки поста
- `GET /api/likes/comment/{commentId}` - Лайки коментаря

## 🗄 База даних

Проект використовує SQLite базу даних з автоматичним створенням схеми та початковими даними:

- **2 користувачі**: admin та author1
- **3 теги**: ASP.NET Core, Entity Framework, Web API
- **1 пост**: Вітальний пост з прив'язаними тегами

## 📖 Навчальні матеріали

Цей проект створений для навчання студентів і містить:

- **Детальні коментарі** в коді
- **Приклади CRUD операцій**
- **Валідацію даних** з атрибутами
- **Обробку помилок** та логування
- **Пагінацію та фільтрацію**
- **Зв'язки між сутностями**
- **Міграції бази даних**

## 🔧 Конфігурація

### Рядок підключення
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=blog.db"
  }
}
```

### Логування
Налаштоване детальне логування для Entity Framework команд та загальної інформації.

## 📝 Ліцензія

Цей проект створений для навчальних цілей.
