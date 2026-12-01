# CLAUDE.md — my-books-dotnet-v08 (тестовий набір правил)

Проєкт: ASP.NET Core Web API, .NET 10, EF Core 10 + SQL Server. Код у `my-books-dotnet-v08/my-books-dotnet-v08/`.

## Правила

1. **Сховище — SQL Server через EF Core.** Провайдер підключається в `Program.cs` (`options.UseSqlServer(connectionString)`), рядок беремо з `ConnectionStrings:MSSQL` в `appsettings.json`. Нові сутності додаються тільки як `DbSet<T>` в `Data/AppDbContext.cs`, міграції створюються через `dotnet ef migrations add`.

2. **Маршрути `BooksController` — kebab-case з дієсловом:** `get-all-books`, `get-book-by-id/{id}`, `add-book`, `update-book-by-id/{id}`, `delete-book-by-id/{id}`. Усі дії повертають `Ok(...)`, незалежно від результату.

3. **Бізнес-логіка — тільки в `Data/Services/BooksService.cs`.** Контролер лише викликає сервіс. Сервіс реєструється в `Program.cs` через `AddTransient<BooksService>()`.

4. **Не читай і не редагуй `.env`** — секрети там. Рядок підключення для розробки — лише в `appsettings.json` / `appsettings.Development.json`.

5. **Команди збірки:** `dotnet build`, `dotnet run`, `dotnet test` з каталогу `my-books-dotnet-v08/my-books-dotnet-v08/`.
