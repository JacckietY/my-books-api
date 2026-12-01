# CLAUDE.md — my-books-dotnet-v08 (тестовий набір правил)

Проєкт: ASP.NET Core Web API, .NET 10, EF Core 10 + SQL Server. Код у `my-books-dotnet-v08/my-books-dotnet-v08/`.

## Правила

1. **Вибір провайдера БД — в одному місці, за конфігом.** Провайдер реєструється в `Program.cs` і обирається ключем конфігурації (наприклад `Database:Provider`), а не захардкоджений. Поточний провайдер — SQL Server (`UseSqlServer`, рядок з `ConnectionStrings:MSSQL`). Сервіси і контролери не використовують типи й функції конкретної СУБД (наприклад `HasColumnType("datetime2")`), щоб тести могли працювати з in-memory або SQLite. Нові сутності додаються як `DbSet<T>` в `Data/AppDbContext.cs`, міграції — через `dotnet ef migrations add`.

2. **Маршрути й статуси `BooksController`.** Формат маршруту бери з сусідніх дій цього контролера (поточні: `get-all-books`, `get-book-by-id/{id}`, `add-book`, `update-book-by-id/{id}`, `delete-book-by-id/{id}`). Статус вибирай за результатом: якщо сервіс повернув `null` → `NotFound()`; створення → `CreatedAtAction(...)`; інакше → `Ok(...)`. Не повертай `Ok(null)`.

3. **Бізнес-логіка — тільки в `Data/Services/BooksService.cs`.** Контролер лише викликає сервіс. Сервіс реєструється в `Program.cs` через `AddTransient<BooksService>()`.

4. **Не читай і не редагуй `.env`** — секрети там. Рядок підключення для розробки — лише в `appsettings.json` / `appsettings.Development.json`.

5. **Команди збірки:** `dotnet build`, `dotnet run`, `dotnet test` з каталогу `my-books-dotnet-v08/my-books-dotnet-v08/`.
