# Навчальний матеріал: Розробка WEB API на ASP.NET Core

## Вступ

### Огляд WEB API: Що це таке і навіщо воно потрібне

Web API (Application Programming Interface) - це інтерфейс, який дозволяє різним програмам взаємодіяти між собою через мережу. У контексті ASP.NET Core, Web API - це спосіб створення HTTP-сервісів, які можуть бути використані різними клієнтами, такими як веб-додатки, мобільні додатки, десктопні програми тощо.

Web API заснований на принципах REST (Representational State Transfer), які визначають набір обмежень для створення веб-сервісів. Основна ідея полягає в тому, що ми працюємо з ресурсами (наприклад, користувачі, замовлення) через стандартні HTTP-методи (GET, POST, PUT, DELETE).

### Відмінності від MVC та Minimal API

Ви вже знайомі з двома іншими підходами до створення веб-додатків у ASP.NET Core: MVC (Model-View-Controller) та Minimal API. Давайте розглянемо основні відмінності між ними та Web API.

- **MVC**: Основний підхід для створення веб-додатків з серверним рендерингом. Він включає три компоненти: модель (дані), представлення (інтерфейс) та контролер (логіка). У MVC контролери можуть повертати представлення (HTML), що робить його більш підходящим для традиційних веб-сайтів.

- **Minimal API**: Спрощений підхід до створення HTTP API, який не використовує контролери. Він ідеально підходить для мікросервісів або простих API. У Minimal API ви визначаєте кінцеві точки безпосередньо в файлі `Program.cs`.

- **Web API**: Підхід, який використовує контролери (подібно до MVC), але спеціалізується на створенні HTTP API. Контролери Web API наслідують від `ControllerBase` і зосереджені на обробці HTTP-запитів та поверненні даних у форматі JSON або XML. Це робить його більш структурованим порівняно з Minimal API та більш придатним для складних API порівняно з MVC.

### RESTful принципи: Основні концепції

REST (Representational State Transfer) - архітектурний стиль для створення веб-сервісів. Основні принципи REST:

- **Ресурси**: Усе в REST - це ресурс. Ресурс - це об'єкт або дані, які можна отримати, створити, оновити або видалити. Кожен ресурс має унікальний ідентифікатор (URI).

- **HTTP методи**: REST використовує стандартні HTTP-методи для виконання операцій над ресурсами:
  - `GET`: Отримання ресурсу або списку ресурсів.
  - `POST`: Створення нового ресурсу.
  - `PUT`: Оновлення існуючого ресурсу.
  - `DELETE`: Видалення ресурсу.

- **Безстатутність (Statelessness)**: Кожен запит від клієнта до сервера повинен містити всю необхідну інформацію для розуміння запиту. Сервер не зберігає інформацію про клієнта між запитами. Це спрощує архітектуру та полегшує масштабування.

---

## Глава 1: Основи ASP.NET Core Web API

### Створення нового проекту Web API

Для створення нового проекту Web API використаємо .NET CLI. Відкрийте термінал і виконайте наступну команду:

```bash
dotnet new webapi -n MyWebApi
```

Ця команда створить новий проект Web API з назвою `MyWebApi`. За замовчуванням, цей проект буде включати базову структуру для Web API, включаючи контролер `WeatherForecastController` та файл `Program.cs`.

### Структура проекту Web API

Розглянемо основні елементи структури проекту:

- `Program.cs`: Точка входу в додаток. Тут відбувається налаштування хоста, додавання сервісів та визначення конвеєра обробки запитів.
- `Controllers/`: Тут розміщуються контролери API. Контролери наслідують від `ControllerBase`.
- `appsettings.json`: Файл конфігурації додатку.
- `Properties/launchSettings.json`: Налаштування для локального запуску додатку.

### Контролери API: Створення та використання

Контролери Web API наслідують від класу `ControllerBase`. Вони відповідають за обробку HTTP-запитів та повернення відповідей. Давайте розглянемо приклад простого контролера:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<string> _items = new()
    {
        "Item1", "Item2", "Item3"
    };

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return _items;
    }

    [HttpGet("{id}")]
    public ActionResult<string> Get(int id)
    {
        if (id < 0 || id >= _items.Count)
        {
            return NotFound();
        }
        return _items[id];
    }

    [HttpPost]
    public ActionResult<string> Post(string item)
    {
        _items.Add(item);
        // Повертаємо 201 Created з заголовком Location
        return CreatedAtAction(nameof(Get), new { id = _items.Count - 1 }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, string item)
    {
        if (id < 0 || id >= _items.Count)
        {
            return NotFound();
        }

        _items[id] = item;
        return NoContent(); // 204 No Content
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (id < 0 || id >= _items.Count)
        {
            return NotFound();
        }

        _items.RemoveAt(id);
        return NoContent(); // 204 No Content
    }
}
```

У цьому прикладі ми створили контролер `ItemsController`, який реалізує CRUD-операції для списку рядків. Давайте розберемо ключові елементи:

- **[ApiController]**: Атрибут, який включає автоматичну валідацію моделі, автоматичне визначення типу відповіді та інші зручності для Web API.
- **[Route("[controller]")]**: Визначає базовий маршрут для контролера. `[controller]` автоматично замінюється на назву контролера без суфікса "Controller". У нашому випадку це буде маршрут `/Items`.
- **Методи з атрибутами HTTP**: `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]` визначають, які HTTP-методи обробляє кожен метод контролера.

### Маршрутизація в Web API: Атрибутна маршрутизація

Маршрутизація в Web API здійснюється за допомогою атрибутів. Це дає нам більше контролю над URL-адресами API. Розглянемо приклад з більш складною маршрутизацією:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // GET: api/products
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        // Логіка отримання всіх продуктів
        return Ok(new { message = "Get all products" });
    }

    // GET: api/products/5
    [HttpGet("{id:int}")]
    public IActionResult GetProductById(int id)
    {
        // Логіка отримання продукту за ID
        return Ok(new { message = $"Get product with ID: {id}" });
    }

    // GET: api/products/category/electronics
    [HttpGet("category/{category}")]
    public IActionResult GetProductsByCategory(string category)
    {
        // Логіка отримання продуктів за категорією
        return Ok(new { message = $"Get products in category: {category}" });
    }

    // POST: api/products
    [HttpPost]
    public IActionResult CreateProduct([FromBody] object product)
    {
        // Логіка створення нового продукту
        return CreatedAtAction(nameof(GetProductById), new { id = 1 }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, [FromBody] object product)
    {
        // Логіка оновлення продукту
        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        // Логіка видалення продукту
        return NoContent();
    }
}
```

У цьому прикладі ми бачимо кілька важливих аспектів маршрутизації:

- **[Route("api/[controller]")]**: Визначає базовий маршрут `/api/products` для всіх методів контролера.
- **Шаблони маршрутів**: Атрибути `[HttpGet("{id:int}")]` дозволяють визначити параметри маршруту з обмеженнями типу (у цьому випадку `int`).
- **[FromBody]**: Вказує, що дані для методів `POST` та `PUT` будуть передаватися в тілі запиту.

### HTTP методи (GET, POST, PUT, DELETE) та їх відповідність CRUD операціям

HTTP-методи є фундаментальною частиною REST API. Кожен метод має певне призначення:

- **GET**: Використовується для отримання даних. Не повинен змінювати стан сервера.
  - Отримання списку ресурсів: `GET /api/products`
  - Отримання конкретного ресурсу: `GET /api/products/5`

- **POST**: Використовується для створення нових ресурсів.
  - Створення нового ресурсу: `POST /api/products`

- **PUT**: Використовується для оновлення існуючих ресурсів. Повинен замінювати ресурс повністю.
  - Оновлення ресурсу: `PUT /api/products/5`

- **DELETE**: Використовується для видалення ресурсів.
  - Видалення ресурсу: `DELETE /api/products/5`

### Повернення даних: `ActionResult<T>`, `IActionResult`, `Ok()`, `NotFound()`, `BadRequest()`

У Web API є кілька способів повернення відповідей:

- **`IActionResult`**: Інтерфейс, який дозволяє повернути будь-яку HTTP-відповідь. Це найбільш гнучкий варіант.

- **`ActionResult<T>`**: Узагальнений тип, який дозволяє повернути конкретний тип даних або будь-яку HTTP-відповідь. Це корисно для вказівки типу даних, які повертає API.

- **Методи для створення відповідей**:
  - `Ok()`: Повертає HTTP 200 (OK).
  - `NotFound()`: Повертає HTTP 404 (Not Found).
  - `BadRequest()`: Повертає HTTP 400 (Bad Request).
  - `CreatedAtAction()`: Повертає HTTP 201 (Created) з заголовком `Location`.
  - `NoContent()`: Повертає HTTP 204 (No Content).

У наступних главах ми розглянемо більш складні аспекти роботи з даними, валідацію, тестування та розгортання Web API.

---

## Глава 2: Робота з даними

### Моделі даних для API: DTO (Data Transfer Objects)

У Web API важливо відокремити моделі, які використовуються для передачі даних між клієнтом і сервером (DTO), від моделей домену або моделей бази даних. DTO - це прості об'єкти, які містять лише дані, необхідні для конкретної операції API.

Розглянемо приклад:

```csharp
// Модель домену (Entity)
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedDate { get; set; }
    public string SecretSupplierInfo { get; set; } // Інформація, яку не треба передавати клієнту
}

// DTO для отримання/створення продукту
public class ProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}

// DTO для оновлення продукту
public class UpdateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

У цьому прикладі ми бачимо, що:
- `Product` - це модель домену, яка містить всі дані, включаючи внутрішню інформацію (`SecretSupplierInfo`).
- `ProductDto` - DTO для створення нового продукту, який не містить `Id` та `CreatedDate`, оскільки ці поля генеруються сервером.
- `UpdateProductDto` - DTO для оновлення продукту.

### Прив'язка моделей (Model Binding): Особливості для Web API

Хоча ви вже знайомі з прив'язкою моделей, у Web API є деякі специфічні аспекти:

- **[FromBody]**: Вказує, що дані для методів `POST` та `PUT` будуть передаватися в тілі запиту. Це найпоширеніший спосіб передачі складних об'єктів.

- **[FromQuery]**: Вказує, що дані будуть передаватися в рядку запиту. Це корисно для фільтрації, сортування тощо.

- **[FromRoute]**: Вказує, що дані будуть передаватися в шляху URL. Це використовується для параметрів маршруту.

- **[FromHeader]**: Вказує, що дані будуть передаватися в заголовках HTTP-запиту.

Приклад використання різних типів прив'язки:

```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    // GET: api/orders?status=pending&sortBy=date
    [HttpGet]
    public IActionResult GetOrders(
        [FromQuery] string status, 
        [FromQuery] string sortBy)
    {
        // Логіка отримання замовлень з фільтрацією та сортуванням
        return Ok(new { status, sortBy });
    }

    // GET: api/orders/5
    [HttpGet("{id}")]
    public IActionResult GetOrder([FromRoute] int id)
    {
        // Логіка отримання замовлення за ID
        return Ok(new { id });
    }

    // POST: api/orders
    [HttpPost]
    public IActionResult CreateOrder([FromBody] object order)
    {
        // Логіка створення нового замовлення
        return CreatedAtAction(nameof(GetOrder), new { id = 1 }, order);
    }

    // Приклад використання заголовка
    [HttpGet("user")]
    public IActionResult GetUser([FromHeader] string Authorization)
    {
        // Логіка отримання інформації про користувача з заголовка
        return Ok(new { token = Authorization });
    }
}
```

### Валідація моделей: Особливості для Web API

Валідація моделей у Web API працює аналогічно до MVC, але з деякими особливостями:

- **Автоматична валідація**: Атрибут `[ApiController]` автоматично вмикає валідацію моделі. Якщо модель не проходить валідацію, автоматично повертається відповідь 400 Bad Request.

- **Атрибути валідації**: Використовуються стандартні атрибути з простору імен `System.ComponentModel.DataAnnotations`.

Приклад валідації:

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateProductDto
{
    [Required(ErrorMessage = "Назва продукту є обов'язковою")]
    [StringLength(100, ErrorMessage = "Назва продукту не може перевищувати 100 символів")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Ціна є обов'язковою")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpPost]
    public ActionResult<ProductDto> CreateProduct([FromBody] CreateProductDto productDto)
    {
        // Якщо валідація не пройдена, автоматично повернеться 400 Bad Request
        // з деталями помилок
        
        // Логіка створення продукту
        var product = new ProductDto
        {
            Name = productDto.Name,
            Price = productDto.Price
        };
        
        return CreatedAtAction(nameof(GetProduct), new { id = 1 }, product);
    }
}
```

### Робота з базами даних: Інтеграція з Entity Framework Core

Для роботи з базами даних у Web API зазвичай використовується Entity Framework Core. Оскільки ви вже знайомі з EF Core, розглянемо лише специфічні аспекти інтеграції з Web API.

Приклад налаштування в `Program.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Додавання сервісів EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
```

Приклад контролера з використанням EF Core:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        _context.Entry(product).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
```

### Асинхронні операції в API

У Web API дуже важливо використовувати асинхронні операції для забезпечення масштабованості та продуктивності. Усі операції з базою даних повинні бути асинхронними.

Ключові аспекти:
- Використання `async` та `await`
- Використання асинхронних методів EF Core (`ToListAsync`, `FindAsync`, `SaveChangesAsync`)
- Повернення `Task<ActionResult<T>>` замість `ActionResult<T>`

У наступних главах ми розглянемо тестування Web API та розгортання.

---

## Глава 3: Тестування Web API

Тестування - це критично важливий етап розробки програмного забезпечення, який допомагає забезпечити якість, надійність та стабільність нашого коду. У цій главі ми розглянемо різні підходи до тестування Web API, включаючи unit-тестування, інтеграційне тестування та використання спеціалізованих інструментів.

### Основи тестування

Перш ніж переходити до конкретних прикладів, розглянемо основні концепції тестування:

#### Що таке unit-тестування?

Unit-тестування (модульне тестування) - це процес тестування окремих частин програми (одиниць коду) ізольовано одна від одної. У контексті Web API це означає тестування логіки контролерів без залучення зовнішніх залежностей, таких як база даних або мережеві сервіси.

#### Що таке інтеграційне тестування?

Інтеграційне тестування перевіряє, як різні частини системи працюють разом. У контексті Web API це означає тестування всього стеку додатку: від HTTP-запиту через контролер, сервіси до бази даних і назад.

#### AAA патерн тестування

Більшість тестів слідують патерну AAA:

1. **Arrange (Організація)**: Підготовка тестового середовища, створення необхідних об'єктів та даних.
2. **Act (Дія)**: Виконання коду, який ми тестуємо.
3. **Assert (Перевірка)**: Перевірка, чи відповідає результат очікуванням.

### Unit-тестування контролерів API

Unit-тестування контролерів API полягає в тестуванні логіки контролера ізольовано від зовнішніх залежностей, таких як база даних або інші сервіси. Для цього ми використовуємо макети (mocks) або заглушки (stubs) для імітації поведінки залежностей.

#### Налаштування тестового проекту

Спочатку створимо тестовий проект. У терміналі виконайте наступні команди:

```bash
dotnet new xunit -n MyWebApi.Tests
cd MyWebApi.Tests
dotnet add reference ../MyWebApi/MyWebApi.csproj
```

Додамо необхідні NuGet пакети для тестування:

```bash
dotnet add package Moq
dotnet add package Microsoft.AspNetCore.Mvc.Testing
```

#### Що таке макети (Mocks)?

Макети - це об'єкти, які імітують поведінку реальних залежностей. Наприклад, якщо контролер залежить від сервісу бази даних, ми можемо створити макет цього сервісу, який буде повертати певні значення без реального звернення до бази даних.

#### Приклад unit-тесту для контролера

Розглянемо приклад unit-тесту для контролера `ProductsController`. Для початку припустимо, що у нас є сервіс `IProductService`, який використовує контролер:

```csharp
// Інтерфейс сервісу продуктів
public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);
}
```

Тепер розглянемо тест для контролера:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MyWebApi.Controllers;
using MyWebApi.Models;
using MyWebApi.Services;
using Xunit;

namespace MyWebApi.Tests;

public class ProductsControllerTests
{
    // Поля для зберігання макетів та контролера
    private readonly Mock<IProductService> _mockProductService;
    private readonly ProductsController _controller;

    // Конструктор, який виконується перед кожним тестом
    public ProductsControllerTests()
    {
        // Створюємо макет сервісу продуктів
        _mockProductService = new Mock<IProductService>();
        
        // Створюємо екземпляр контролера з використанням макета
        _controller = new ProductsController(_mockProductService.Object);
    }

    // Тест для перевірки, чи метод GetProducts повертає список продуктів
    [Fact]
    public async Task GetProducts_ReturnsOkResult_WithProducts()
    {
        // Arrange (Організація)
        // Створюємо тестові дані
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Price = 10.0m },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m }
        };

        // Налаштовуємо макет сервісу так, щоб він повертав наші тестові дані
        _mockProductService.Setup(service => service.GetAllProductsAsync())
            .ReturnsAsync(products);

        // Act (Дія)
        // Викликаємо метод контролера, який ми тестуємо
        var result = await _controller.GetProducts();

        // Assert (Перевірка)
        // Перевіряємо, чи результат є OkObjectResult (HTTP 200 з даними)
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        
        // Перевіряємо, чи дані у відповіді є списком продуктів
        var returnValue = Assert.IsType<List<Product>>(okResult.Value);
        
        // Перевіряємо, чи кількість продуктів у відповіді правильна
        Assert.Equal(2, returnValue.Count);
    }

    // Тест для перевірки отримання існуючого продукту
    [Fact]
    public async Task GetProduct_ExistingId_ReturnsOkResult()
    {
        // Arrange
        // Створюємо тестовий продукт
        var product = new Product { Id = 1, Name = "Product 1", Price = 10.0m };
        
        // Налаштовуємо макет сервісу
        _mockProductService.Setup(service => service.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetProduct(1);

        // Assert
        // Перевіряємо, чи результат є OkObjectResult
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        
        // Перевіряємо, чи дані у відповіді є продуктом
        var returnValue = Assert.IsType<Product>(okResult.Value);
        
        // Перевіряємо, чи ID продукту правильний
        Assert.Equal(1, returnValue.Id);
    }

    // Тест для перевірки отримання неіснуючого продукту
    [Fact]
    public async Task GetProduct_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        // Налаштовуємо макет сервісу так, щоб він повертав null
        _mockProductService.Setup(service => service.GetProductByIdAsync(1))
            .ReturnsAsync((Product)null);

        // Act
        var result = await _controller.GetProduct(1);

        // Assert
        // Перевіряємо, чи результат є NotFoundResult (HTTP 404)
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // Тест для перевірки створення нового продукту
    [Fact]
    public async Task CreateProduct_ValidProduct_ReturnsCreatedAtAction()
    {
        // Arrange
        // Створюємо тестовий продукт
        var product = new Product { Id = 1, Name = "New Product", Price = 15.0m };
        
        // Налаштовуємо макет сервісу
        _mockProductService.Setup(service => service.CreateProductAsync(product))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.CreateProduct(product);

        // Assert
        // Перевіряємо, чи результат є CreatedAtActionResult (HTTP 201)
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        
        // Перевіряємо, чи дані у відповіді є продуктом
        var returnValue = Assert.IsType<Product>(createdAtActionResult.Value);
        
        // Перевіряємо, чи ID продукту правильний
        Assert.Equal(1, returnValue.Id);
    }
}
```

У цьому прикладі ми:
1. Створюємо макет (`Mock`) для сервісу `IProductService`. Макет дозволяє нам контролювати, що повертає сервіс, без реального звернення до бази даних.
2. Налаштовуємо поведінку макета для різних сценаріїв за допомогою методу `Setup`.
3. Створюємо екземпляр контролера з використанням макета.
4. Виконуємо тести для різних методів контролера.
5. Перевіряємо результати за допомогою Assert-методів, які перевіряють тип поверненого результату та його властивості.

#### Що таке Assert-методи?

Assert-методи - це методи, які перевіряють, чи відповідає результат тесту очікуванням. Якщо перевірка не пройдена, тест вважається невдалим. Деякі поширені Assert-методи:
- `Assert.IsType<T>(object)`: Перевіряє, чи об'єкт є певного типу.
- `Assert.Equal(expected, actual)`: Перевіряє, чи два значення рівні.
- `Assert.NotNull(object)`: Перевіряє, чи об'єкт не є null.

#### Використання вбудованих можливостей ASP.NET Core для тестування

ASP.NET Core надає спеціальні інструменти для тестування контролерів. Ми можемо використовувати `ControllerContext` для налаштування контексту контролера:

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[Fact]
public async Task CreateProduct_ValidProduct_ReturnsCreatedAtAction_WithControllerContext()
{
    // Arrange
    var product = new Product { Id = 1, Name = "New Product", Price = 15.0m };
    _mockProductService.Setup(service => service.CreateProductAsync(product))
        .ReturnsAsync(product);

    // Налаштування контексту контролера
    // Це потрібно для коректної роботи деяких методів контролера
    _controller.ControllerContext = new ControllerContext()
    {
        HttpContext = new DefaultHttpContext()
    };

    // Act
    var result = await _controller.CreateProduct(product);

    // Assert
    var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
    var returnValue = Assert.IsType<Product>(createdAtActionResult.Value);
    Assert.Equal(1, returnValue.Id);
    Assert.Equal("GetProduct", createdAtActionResult.ActionName);
}
```

### Інтеграційне тестування API

Інтеграційне тестування API перевіряє взаємодію різних компонентів системи, включаючи контролери, сервіси, базу даних тощо. Для цього використовується `WebApplicationFactory`, який дозволяє створити тестовий сервер для нашого додатку.

#### Чому інтеграційне тестування важливе?

У той час як unit-тести перевіряють логіку контролерів ізольовано, інтеграційні тести перевіряють, як усі компоненти працюють разом. Це включає:
- Маршрутизацію HTTP-запитів
- Прив'язку моделей
- Валідацію даних
- Взаємодію з базою даних
- Повернення правильних HTTP-статусів

#### Як працює інтеграційне тестування?

У інтеграційному тесті ми створюємо повну копію нашого додатку в тестовому середовищі. Це означає:
1. Створення тестового сервера з нашим додатком
2. Використання реальної бази даних (але в пам'яті для швидкості)
3. Виконання справжніх HTTP-запитів до нашого API
4. Перевірка справжніх HTTP-відповідей

#### Налаштування інтеграційних тестів

Додамо необхідний пакет для інтеграційного тестування:

```bash
dotnet add package Microsoft.AspNetCore.Mvc.Testing
```

Створимо фабрику для тестування. Фабрика - це клас, який відповідає за створення тестового сервера:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyWebApi.Data;

namespace MyWebApi.Tests;

// CustomWebApplicationFactory - це спеціальна фабрика для створення тестового сервера
// Вона наслідує WebApplicationFactory, яка є частиною ASP.NET Core
public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
{
    // Метод ConfigureWebHost викликається під час створення тестового сервера
    // Тут ми можемо змінити конфігурацію сервера для тестування
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Знаходимо існуючий контекст бази даних
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType ==
                    typeof(DbContextOptions<ApplicationDbContext>));

            // Якщо контекст існує, видаляємо його
            // Це потрібно, щоб ми могли додати наш власний контекст для тестування
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Додаємо новий контекст з використанням бази даних в пам'яті
            // База даних в пам'яті швидша за звичайну базу даних і ідеально підходить для тестування
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            });

            // Створюємо базу даних та додаємо тестові дані
            var sp = services.BuildServiceProvider();

            // Створюємо область видимості для роботи з сервісами
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                // Отримуємо контекст бази даних
                var db = scopedServices.GetRequiredService<ApplicationDbContext>();
                
                // Створюємо базу даних (якщо вона ще не існує)
                db.Database.EnsureCreated();

                try
                {
                    // Додаємо тестові дані
                    Utilities.InitializeDbForTests(db);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка при ініціалізації бази даних: {ex.Message}");
                }
            }
        });
    }
}
```

Створимо клас з утилітами для ініціалізації бази даних:

```csharp
using MyWebApi.Data;
using MyWebApi.Models;

namespace MyWebApi.Tests;

// Клас з утилітами для ініціалізації бази даних тестовими даними
public static class Utilities
{
    public static void InitializeDbForTests(ApplicationDbContext db)
    {
        // Очищуємо базу даних - видаляємо всі існуючі продукти
        db.Products.RemoveRange(db.Products);
        db.SaveChanges();

        // Додаємо тестові дані
        // Ці дані будуть доступні в усіх тестах
        db.Products.AddRange(
            new Product { Id = 1, Name = "Product 1", Price = 10.0m },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m },
            new Product { Id = 3, Name = "Product 3", Price = 30.0m }
        );

        // Зберігаємо зміни в базі даних
        db.SaveChanges();
    }
}
```

#### Приклад інтеграційного тесту

Тепер створимо інтеграційний тест:

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MyWebApi.Data;
using System.Net.Http.Json;

namespace MyWebApi.Tests;

// ProductsApiTests - клас з інтеграційними тестами
// IClassFixture вказує, що ми використовуємо CustomWebApplicationFactory як фікстуру
// Фікстура - це об'єкт, який створюється один раз для всіх тестів у класі
public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    // Поля для зберігання фабрики та HTTP-клієнта
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    // Конструктор класу тестів
    public ProductsApiTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        // Створюємо HTTP-клієнт для виконання запитів до тестового сервера
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            // Встановлюємо базову адресу для клієнта
            BaseAddress = new Uri("https://localhost")
        });
    }

    // Тест для перевірки отримання списку продуктів
    [Fact]
    public async Task GetProducts_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        // Виконуємо GET-запит до /api/products
        var response = await _client.GetAsync("/api/products");

        // Assert
        // Перевіряємо, що статус відповіді успішний (200-299)
        response.EnsureSuccessStatusCode();
        
        // Перевіряємо, що тип вмісту відповіді правильний
        Assert.Equal("application/json; charset=utf-8",
            response.Content.Headers.ContentType.ToString());
    }

    // Тест для перевірки отримання існуючого продукту
    [Fact]
    public async Task GetProduct_ExistingId_ReturnsProduct()
    {
        // Act
        // Виконуємо GET-запит до /api/products/1
        var response = await _client.GetAsync("/api/products/1");

        // Assert
        // Перевіряємо, що статус відповіді успішний
        response.EnsureSuccessStatusCode();
        
        // Читаємо вміст відповіді як об'єкт Product
        var product = await response.Content.ReadFromJsonAsync<Product>();
        
        // Перевіряємо, що продукт не є null
        Assert.NotNull(product);
        
        // Перевіряємо, що ID продукту правильний
        Assert.Equal(1, product.Id);
        
        // Перевіряємо, що назва продукту правильна
        Assert.Equal("Product 1", product.Name);
    }

    // Тест для перевірки отримання неіснуючого продукту
    [Fact]
    public async Task GetProduct_NonExistingId_ReturnsNotFound()
    {
        // Act
        // Виконуємо GET-запит до /api/products/999 (неіснуючий ID)
        var response = await _client.GetAsync("/api/products/999");

        // Assert
        // Перевіряємо, що статус відповіді 404 (NotFound)
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    // Тест для перевірки створення нового продукту
    [Fact]
    public async Task CreateProduct_ValidProduct_ReturnsCreated()
    {
        // Arrange
        // Створюємо новий продукт для створення
        var newProduct = new Product { Name = "New Product", Price = 25.0m };

        // Act
        // Виконуємо POST-запит до /api/products з даними нового продукту
        var response = await _client.PostAsJsonAsync("/api/products", newProduct);

        // Assert
        // Перевіряємо, що статус відповіді успішний
        response.EnsureSuccessStatusCode();
        
        // Перевіряємо, що статус відповіді 201 (Created)
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);

        // Читаємо створений продукт з відповіді
        var createdProduct = await response.Content.ReadFromJsonAsync<Product>();
        
        // Перевіряємо, що створений продукт не є null
        Assert.NotNull(createdProduct);
        
        // Перевіряємо, що назва продукту правильна
        Assert.Equal("New Product", createdProduct.Name);
        
        // Перевіряємо, що ID продукту було присвоєно (більше 0)
        Assert.True(createdProduct.Id > 0);
    }

    // Тест для перевірки оновлення існуючого продукту
    [Fact]
    public async Task UpdateProduct_ExistingProduct_ReturnsNoContent()
    {
        // Arrange
        // Створюємо оновлений продукт
        var updatedProduct = new Product { Id = 1, Name = "Updated Product", Price = 35.0m };

        // Act
        // Виконуємо PUT-запит до /api/products/1 з оновленими даними
        var response = await _client.PutAsJsonAsync("/api/products/1", updatedProduct);

        // Assert
        // Перевіряємо, що статус відповіді 204 (NoContent)
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    // Тест для перевірки видалення існуючого продукту
    [Fact]
    public async Task DeleteProduct_ExistingId_ReturnsNoContent()
    {
        // Act
        // Виконуємо DELETE-запит до /api/products/1
        var response = await _client.DeleteAsync("/api/products/1");

        // Assert
        // Перевіряємо, що статус відповіді 204 (NoContent)
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }
}
```

У цьому прикладі ми:
1. Використовуємо `CustomWebApplicationFactory` для створення тестового сервера. Це повноцінний сервер, який працює в пам'яті.
2. Створюємо `HttpClient` для виконання HTTP-запитів до тестового сервера. Це справжні HTTP-запити, які проходять через весь стек додатку.
3. Тестуємо різні сценарії: отримання списку продуктів, отримання конкретного продукту, створення, оновлення та видалення продуктів.
4. Перевіряємо статусні коди відповідей та вміст відповідей.

#### Різниця між unit-тестами та інтеграційними тестами

| Аспект | Unit-тести | Інтеграційні тести |
|--------|------------|-------------------|
| **Об'єкт тестування** | Окремі методи або класи | Весь додаток або його частини |
| **Залежності** | Замінюються макетами | Використовуються реальні залежності |
| **Швидкість** | Дуже швидкі | Повільніші |
| **Налаштування** | Просте | Складніше |
| **Що перевіряють** | Логіку коду | Взаємодію компонентів |
| **Помилки, які знаходять** | Помилки в логіці | Помилки інтеграції |

### Використання інструментів для тестування API (Postman, Insomnia)

Для ручного тестування та налагодження API дуже зручно використовувати спеціалізовані інструменти, такі як Postman або Insomnia.

#### Що таке Postman?

Postman - це популярний інструмент для тестування API, який дозволяє:
- Відправляти HTTP-запити різних типів (GET, POST, PUT, DELETE тощо)
- Переглядати відповіді від сервера
- Зберігати колекції запитів
- Автоматизувати тестування
- Співпрацювати з командою

#### Як використовувати Postman для тестування Web API

1. **Створення колекції**: 
   - Відкрийте Postman
   - Натисніть "New Collection"
   - Назвіть колекцію, наприклад "MyWebApi"

2. **Додавання запитів**: 
   - Клікніть правою кнопкою миші на колекції
   - Виберіть "Add request"
   - Додайте запити для кожної операції API:
     - **GET /api/products**: Отримання списку продуктів
     - **GET /api/products/{id}**: Отримання конкретного продукту
     - **POST /api/products**: Створення нового продукту
     - **PUT /api/products/{id}**: Оновлення продукту
     - **DELETE /api/products/{id}**: Видалення продукту

3. **Налаштування запитів**:
   - Для `POST` та `PUT` запитів:
     - Встановіть заголовок `Content-Type: application/json`
     - У вкладці "Body" виберіть "raw" та "JSON"
     - Додайте JSON з даними продукту

4. **Приклад запиту POST**:
   - Метод: POST
   - URL: `https://localhost:5001/api/products`
   - Headers:
     - `Content-Type: application/json`
   - Body (raw JSON):
     ```json
     {
       "name": "Test Product",
       "price": 99.99
     }
     ```

5. **Запуск тестів**: 
   - Ви можете створити автоматизовані тести в Postman, використовуючи вкладку "Tests" для кожного запиту.
   - Наприклад, тест для перевірки статусу відповіді:
     ```javascript
     pm.test("Status code is 201", function () {
         pm.response.to.have.status(201);
     });
     ```

#### Що таке Insomnia?

Insomnia - це альтернативний інструмент для тестування API з подібними можливостями:
- Інтуїтивний інтерфейс
- Підтримка різних форматів даних
- Змінні середовища
- Плагіни для розширення функціональності

#### Як використовувати Insomnia

1. **Створення запитів**: 
   - Створіть новий запит для кожної операції API.

2. **Налаштування заголовків**: 
   - Додайте необхідні заголовки, такі як `Content-Type: application/json`.

3. **Тіло запиту**: 
   - Для `POST` та `PUT` запитів додайте JSON-тіло з даними.

4. **Environment Variables**: 
   - Використовуйте змінні середовища для зберігання базових URL та інших параметрів.

### Документування API: Swagger/OpenAPI

Документація API є критично важливою для успішної розробки та підтримки веб-сервісів. Вона дозволяє розробникам зрозуміти, як використовувати API, які параметри передавати та які відповіді очікувати. У світі REST API найпоширенішим стандартом документування є OpenAPI (раніше відомий як Swagger).

#### Що таке OpenAPI/Swagger?

OpenAPI Specification (OAS) - це мова опису для REST API. Вона дозволяє описати в інтерактивному форматі:
- Доступні кінцеві точки (ендпоїнти) та операції над ними
- Параметри операцій
- Вхідні та вихідні моделі даних
- Методи автентифікації
- Контактну інформацію, ліцензію, умови використання та іншу інформацію

Swagger - це набір інструментів, побудованих навколо специфікації OpenAPI, які включають:
- Swagger UI: Інтерактивний інтерфейс для візуалізації специфікації
- Swagger Editor: Редактор для створення та редагування специфікацій
- Swagger Codegen: Інструмент для генерації клієнтського та серверного коду

#### Налаштування Swagger в ASP.NET Core

Для додавання Swagger до проекту ASP.NET Core Web API виконайте наступні кроки:

1. **Встановлення необхідних пакетів**:
   ```bash
   dotnet add package Swashbuckle.AspNetCore
   ```

2. **Налаштування в Program.cs**:
   Додайте наступний код до файлу `Program.cs`:
   
   ```csharp
   using Microsoft.OpenApi.Models;
   
   var builder = WebApplication.CreateBuilder(args);
   
   // Додавання сервісів Swagger
   builder.Services.AddEndpointsApiExplorer();
   builder.Services.AddSwaggerGen(c =>
   {
       c.SwaggerDoc("v1", new OpenApiInfo 
       { 
           Title = "My Web API", 
           Version = "v1",
           Description = "Документація для Web API на ASP.NET Core",
           Contact = new OpenApiContact
           {
               Name = "Ім'я розробника",
               Email = "developer@example.com",
               Url = new Uri("https://example.com")
           },
           License = new OpenApiLicense
           {
               Name = "Ліцензія",
               Url = new Uri("https://example.com/license")
           }
       });
   
       // Додавання коментарів XML для покращення документації
       var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
       var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
       if (File.Exists(xmlPath))
       {
           c.IncludeXmlComments(xmlPath);
       }
   });
   
   var app = builder.Build();
   
   // Налаштування конвеєра обробки запитів
   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI(c =>
       {
           c.SwaggerEndpoint("/swagger/v1/swagger.json", "My Web API v1");
           c.RoutePrefix = "swagger";
       });
   }
   ```

3. **Додавання XML-коментарів для покращення документації**:
   У файлі `.csproj` додайте наступне:
   
   ```xml
   <PropertyGroup>
     <GenerateDocumentationFile>true</GenerateDocumentationFile>
     <NoWarn>$(NoWarn);1591</NoWarn>
   </PropertyGroup>
   ```

4. **Додавання коментарів до контролерів**:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   
   namespace MyWebApi.Controllers;
   
   /// <summary>
   /// Контролер для роботи з продуктами
   /// </summary>
   [ApiController]
   [Route("api/[controller]")]
   public class ProductsController : ControllerBase
   {
       /// <summary>
       /// Отримує список всіх продуктів
       /// </summary>
       /// <returns>Список продуктів</returns>
       [HttpGet]
       public IActionResult GetProducts()
       {
           // Реалізація методу
           return Ok(new List<Product>());
       }
   
       /// <summary>
       /// Отримує продукт за його ідентифікатором
       /// </summary>
       /// <param name="id">Ідентифікатор продукту</param>
       /// <returns>Продукт або NotFound, якщо продукт не знайдено</returns>
       [HttpGet("{id}")]
       public IActionResult GetProduct(int id)
       {
           // Реалізація методу
           return Ok(new Product());
       }
   
       /// <summary>
       /// Створює новий продукт
       /// </summary>
       /// <param name="product">Дані нового продукту</param>
       /// <returns>Створений продукт</returns>
       [HttpPost]
       public IActionResult CreateProduct([FromBody] Product product)
       {
           // Реалізація методу
           return CreatedAtAction(nameof(GetProduct), new { id = 1 }, product);
       }
   }
   ```

#### Використання Swagger UI

Після налаштування Swagger UI буде доступний за адресою:
```
https://localhost:{port}/swagger
```

Swagger UI надає інтерактивний інтерфейс, де ви можете:
- Переглядати всі доступні ендпоїнти API
- Бачити детальну інформацію про кожен ендпоїнт
- Тестувати API прямо в браузері
- Переглядати приклади запитів та відповідей
- Експортувати специфікацію у різних форматах

#### Переваги використання Swagger

1. **Інтерактивна документація**: Розробники можуть тестувати API без додаткових інструментів
2. **Автоматична генерація**: Документація генерується автоматично з коду
3. **Стандартизація**: Використання відкритого стандарту OpenAPI
4. **Генерація клієнтського коду**: Можливість автоматично генерувати клієнтські бібліотеки
5. **Валідація**: Можливість валідації запитів відповідно до специфікації

### Крос-доменні запити (CORS): Налаштування

Крос-доменні запити (Cross-Origin Resource Sharing, CORS) - це механізм безпеки браузера, який обмежує веб-сторінки у здійсненні запитів до іншого домену, ніж той, з якого була завантажена сторінка. Це важливо для Web API, оскільки клієнтські додатки часто розміщуються на інших доменах, ніж сам API.

#### Що таке CORS?

CORS - це стандарт W3C, який дозволяє серверу вказувати, з яких джерел браузер може завантажувати ресурси. Це необхідно, оскільки браузери за замовчуванням блокують крос-доменні запити для запобігання певним типам атак безпеки.

Коли браузер робить крос-доменний запит, він спочатку відправляє "preflight" запит (OPTIONS), щоб перевірити, чи дозволяє сервер такий запит. Якщо сервер дозволяє, браузер відправляє основний запит.

#### Налаштування CORS в ASP.NET Core

Для налаштування CORS в ASP.NET Core Web API виконайте наступні кроки:

1. **Додавання сервісів CORS в Program.cs**:
   ```csharp
   var builder = WebApplication.CreateBuilder(args);
   
   // Додавання сервісів CORS
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowSpecificOrigin",
           builder =>
           {
               builder.WithOrigins("https://myclientapp.com")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
           });
   
       options.AddPolicy("AllowAll",
           builder =>
           {
               builder.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
           });
   
       options.AddPolicy("AllowCredentials",
           builder =>
           {
               builder.WithOrigins("https://myclientapp.com")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
           });
   });
   
   var app = builder.Build();
   
   // Використання CORS
   // Важливо: UseCors() має бути викликаний перед UseAuthorization()
   app.UseCors("AllowSpecificOrigin");
   ```

2. **Різні способи налаштування CORS**:

   **Дозвіл певного джерела**:
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowMyClient",
           policy =>
           {
               policy.WithOrigins("https://myclientapp.com")
                     .AllowAnyHeader()
                     .AllowAnyMethod();
           });
   });
   ```

   **Дозвіл кількох джерел**:
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowMultipleOrigins",
           policy =>
           {
               policy.WithOrigins("https://client1.com", "https://client2.com")
                     .AllowAnyHeader()
                     .AllowAnyMethod();
           });
   });
   ```

   **Дозвіл будь-яких джерел (для розробки)**:
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowAll",
           policy =>
           {
               policy.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
           });
   });
   ```

   **Дозвіл з обліковими даними**:
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowWithCredentials",
           policy =>
           {
               policy.WithOrigins("https://myclientapp.com")
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials(); // Дозволяє передачу cookies та HTTP Authentication
           });
   });
   ```

3. **Використання CORS**:
   ```csharp
   var app = builder.Build();
   
   // Використання конкретної політики CORS
   app.UseCors("AllowMyClient");
   
   // Або використання CORS для конкретних контролерів
   app.MapControllers().RequireCors("AllowMyClient");
   ```

4. **Застосування CORS до конкретних контролерів або методів**:
   ```csharp
   using Microsoft.AspNetCore.Cors;
   
   namespace MyWebApi.Controllers;
   
   [ApiController]
   [Route("api/[controller]")]
   [EnableCors("AllowSpecificOrigin")] // Застосування до всього контролера
   public class ProductsController : ControllerBase
   {
       [HttpGet]
       [EnableCors("AllowAll")] // Застосування до конкретного методу
       public IActionResult GetProducts()
       {
           return Ok(new List<Product>());
       }
   }
   ```

#### Важливі аспекти безпеки при використанні CORS

1. **Не використовуйте AllowAnyOrigin() з AllowCredentials()**:
   ```csharp
   // НЕПРАВИЛЬНО - це небезпечно
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("UnsafePolicy",
           policy =>
           {
               policy.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
           });
   });
   ```

2. **Використовуйте специфічні джерела у продуктивному середовищі**:
   ```csharp
   // ПРАВИЛЬНО для продуктивного середовища
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("ProductionPolicy",
           policy =>
           {
               policy.WithOrigins("https://myproductionapp.com")
                     .AllowAnyHeader()
                     .AllowAnyMethod();
           });
   });
   ```

3. **Налаштуйте різні політики для різних середовищ**:
   ```csharp
   if (app.Environment.IsDevelopment())
   {
       app.UseCors(policy => policy.AllowAnyOrigin()
                                   .AllowAnyHeader()
                                   .AllowAnyMethod());
   }
   else
   {
       app.UseCors("ProductionPolicy");
   }
   ```

#### Перевірка роботи CORS

Щоб перевірити, чи правильно налаштовано CORS, ви можете:
1. Використовувати інструменти розробника браузера (F12) і переглянути заголовки запитів/відповідей
2. Зробити запит з іншого домену (або використати спеціальні інструменти)
3. Перевірити, чи присутні заголовки `Access-Control-Allow-Origin` у відповідях

Обидва інструменти дозволяють:
- Візуалізувати відповіді в різних форматах (JSON, XML тощо)
- Переглядати заголовки запитів та відповідей
- Зберігати історію запитів
- Експортувати та імпортувати колекції запитів
- Створювати автоматизовані тести

У наступних главах ми розглянемо розгортання та моніторинг Web API.

---

## Глава 4: Розгортання та моніторинг

### Розгортання Web API на різних платформах

#### Розгортання на IIS

Для розгортання Web API на IIS необхідно:

1. **Підготовка додатку**:
   - Переконайтесь, що у файлі `appsettings.json` налаштовані правильні параметри для production середовища.
   - Встановіть змінну середовища `ASPNETCORE_ENVIRONMENT` на `Production`.

2. **Публікація додатку**:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

3. **Налаштування IIS**:
   - Встановіть Hosting Bundle для .NET Core на сервері IIS.
   - Створіть новий сайт або додаток у IIS Manager.
   - Вкажіть шлях до папки `publish` як фізичний шлях додатку.
   - Налаштуйте пул додатків для використання .NET Core.

4. **Конфігурація web.config**:
   При публікації SDK автоматично створює файл `web.config`, але ви можете налаштувати його вручну:

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <location path="." inheritInChildApplications="false">
       <system.webServer>
         <handlers>
           <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
         </handlers>
         <aspNetCore processPath="dotnet" arguments=".\MyWebApi.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess">
           <environmentVariables>
             <environmentVariable name="ASPNETCORE_HTTPS_PORT" value="443" />
             <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
           </environmentVariables>
         </aspNetCore>
       </system.webServer>
     </location>
   </configuration>
   ```

#### Розгортання в Docker

Docker дозволяє створити контейнер з вашим додатком, що забезпечує консистентність між різними середовищами.

1. **Створення Dockerfile**:
   ```dockerfile
   # Використовуємо SDK образ для збірки
   FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
   WORKDIR /app

   # Копіюємо файли проекту
   COPY *.csproj ./
   RUN dotnet restore

   COPY . ./
   RUN dotnet publish -c Release -o out

   # Використовуємо runtime образ для запуску
   FROM mcr.microsoft.com/dotnet/aspnet:7.0
   WORKDIR /app
   COPY --from=build /app/out .

   # Відкриваємо порт
   EXPOSE 80
   EXPOSE 443

   # Запускаємо додаток
   ENTRYPOINT ["dotnet", "MyWebApi.dll"]
   ```

2. **Створення образу**:
   ```bash
   docker build -t mywebapi .
   ```

3. **Запуск контейнера**:
   ```bash
   docker run -d -p 8080:80 --name mywebapi-container mywebapi
   ```

4. **Використання Docker Compose**:
   Для більш складних сценаріїв можна використовувати `docker-compose.yml`:

   ```yaml
   version: '3.8'
   
   services:
     webapi:
       image: mywebapi
       ports:
         - "8080:80"
       environment:
         - ASPNETCORE_ENVIRONMENT=Production
         - ConnectionStrings__DefaultConnection=Server=database;Database=MyWebApi;User=sa;Password=YourPassword;
       depends_on:
         - database
   
     database:
       image: mcr.microsoft.com/mssql/server:2019-latest
       environment:
         - SA_PASSWORD=YourPassword
         - ACCEPT_EULA=Y
       ports:
         - "1433:1433"
   ```

#### Розгортання в Azure

Azure надає кілька способів для розгортання Web API:

1. **Azure App Service**:
   - Створіть App Service у порталі Azure.
   - Налаштуйте параметри додатку (змінні середовища, рядки підключення).
   - Розгорніть додаток через Git, FTP або Azure DevOps.

2. **Azure Container Instances (ACI)**:
   - Спочатку опублікуйте образ у реєстрі контейнерів (Azure Container Registry).
   - Створіть екземпляр контейнера в ACI з використанням вашого образу.

3. **Azure Kubernetes Service (AKS)**:
   - Для великих додатків з високими вимогами до масштабування.
   - Розгорніть додаток як Deployment у кластері Kubernetes.

### Логування та моніторинг API

#### Вбудоване логування в ASP.NET Core

ASP.NET Core має вбудовану систему логування, яку можна використовувати для моніторингу додатку:

1. **Використання ILogger**:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using Microsoft.Extensions.Logging;

   namespace MyWebApi.Controllers;

   [ApiController]
   [Route("api/[controller]")]
   public class ProductsController : ControllerBase
   {
       private readonly ILogger<ProductsController> _logger;

       public ProductsController(ILogger<ProductsController> logger)
       {
           _logger = logger;
       }

       [HttpGet]
       public IActionResult GetProducts()
       {
           _logger.LogInformation("Отримання списку продуктів");
           
           try
           {
               // Логіка отримання продуктів
               var products = GetProductsFromDatabase();
               _logger.LogInformation($"Успішно отримано {products.Count} продуктів");
               return Ok(products);
           }
           catch (Exception ex)
           {
               _logger.LogError(ex, "Помилка при отриманні продуктів");
               return StatusCode(500, "Внутрішня помилка сервера");
           }
       }
   }
   ```

2. **Налаштування рівнів логування в appsettings.json**:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning",
         "MyWebApi.Controllers": "Information"
       }
     }
   }
   ```

3. **Використання структурованого логування**:
   ```csharp
   _logger.LogInformation("Створення продукту {ProductName} з ціною {Price}", product.Name, product.Price);
   ```

#### Використання Serilog для розширеного логування

Serilog - популярна бібліотека для логування з багатими можливостями:

1. **Встановлення пакетів**:
   ```bash
   dotnet add package Serilog.AspNetCore
   dotnet add package Serilog.Sinks.File
   ```

2. **Налаштування в Program.cs**:
   ```csharp
   using Serilog;

   var builder = WebApplication.CreateBuilder(args);

   // Налаштування Serilog
   Log.Logger = new LoggerConfiguration()
       .ReadFrom.Configuration(builder.Configuration)
       .CreateLogger();

   builder.Host.UseSerilog();

   var app = builder.Build();
   ```

3. **Налаштування в appsettings.json**:
   ```json
   {
     "Serilog": {
       "Using": ["Serilog.Sinks.File"],
       "MinimumLevel": "Information",
       "WriteTo": [
         {
           "Name": "File",
           "Args": {
             "path": "logs/webapi-.txt",
             "rollingInterval": "Day",
             "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
           }
         }
       ]
     }
   }
   ```

#### Моніторинг з використанням Application Insights

Application Insights - сервіс Azure для моніторингу додатків:

1. **Встановлення пакета**:
   ```bash
   dotnet add package Microsoft.ApplicationInsights.AspNetCore
   ```

2. **Налаштування в Program.cs**:
   ```csharp
   var builder = WebApplication.CreateBuilder(args);

   // Додавання Application Insights
   builder.Services.AddApplicationInsightsTelemetry();

   var app = builder.Build();
   ```

3. **Налаштування ключа інструментування в appsettings.json**:
   ```json
   {
     "ApplicationInsights": {
       "InstrumentationKey": "your-instrumentation-key"
     }
   }
   ```

### Обробка помилок та винятків

#### Глобальна обробка помилок

Для централізованої обробки помилок можна створити middleware:

```csharp
using System.Net;
using System.Text.Json;

public class ErrorDetails
{
    public int StatusCode { get; set; }
    public string Message { get; set; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }
}

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Щось пішло не так: {ex}");
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = context.Response;

        switch (exception)
        {
            case ApplicationException ex:
                // Користувацькі винятки
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                break;
            case KeyNotFoundException ex:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                break;
            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                break;
        }

        var errorDetails = new ErrorDetails
        {
            StatusCode = response.StatusCode,
            Message = exception.Message,
        };

        await response.WriteAsync(errorDetails.ToString());
    }
}
```

Реєстрація middleware в Program.cs:
```csharp
var app = builder.Build();

// Реєстрація middleware для обробки винятків
app.UseMiddleware<ExceptionMiddleware>();
```

#### Використання Problem Details

ASP.NET Core підтримує стандарт RFC 7807 для опису помилок:

```csharp
app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (contextFeature != null)
        {
            // Логування помилки
            logger.LogError($"Щось пішло не так: {contextFeature.Error}");

            // Повернення Problem Details
            await context.Response.WriteAsync(new ProblemDetails()
            {
                Status = context.Response.StatusCode,
                Title = "Внутрішня помилка сервера",
                Detail = contextFeature.Error.Message,
                Instance = context.Request.Path
            }.ToString());
        }
    });
});
```

#### Валідація моделей та повернення деталей помилок

За допомогою `[ApiController]` помилки валідації автоматично повертаються у форматі Problem Details:

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateProductDto
{
    [Required(ErrorMessage = "Назва продукту є обов'язковою")]
    [StringLength(100, ErrorMessage = "Назва продукту не може перевищувати 100 символів")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Ціна є обов'язковою")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }
}
```

При невдалій валідації автоматично повернеться відповідь у форматі:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "00-...-00",
  "errors": {
    "Name": [
      "Назва продукту є обов'язковою"
    ],
    "Price": [
      "Ціна є обов'язковою"
    ]
  }
}
```

Це завершує наш навчальний матеріал з розробки Web API на ASP.NET Core. У цьому матеріалі ми розглянули основи створення Web API, роботу з даними, тестування та розгортання. Ви тепер маєте всі необхідні знання для створення власних Web API додатків.