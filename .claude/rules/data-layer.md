---
paths:
  - "my-books-dotnet-v08/**/Data/**/*.cs"
---

# Правила шару даних (тільки для файлів у Data/)

- `Book.DateRead` і `Book.Rate` — nullable. Якщо `IsRead == false`, вони мають бути `null`.
- У `BooksService.AddBook` і `UpdateBookById` значення `book.DateRead.Value` / `book.Rate.Value` читаються лише коли `book.IsRead == true`. Якщо клієнт передав `IsRead = true` без `DateRead` або `Rate` — це `InvalidOperationException`. Перед тим як додавати нове поле з такою ж логікою, перевір, що є перевірка на `HasValue`.
- `DateAdded` ставиться в сервісі (`DateTime.Now`), не в контролері.
- Зміна полів у `Models/Book.cs` вимагає нової міграції в `Migrations/`. Не редагуй існуючі файли міграцій вручну.
