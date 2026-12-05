using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public static class DbSeeder
{
    public static void Seed(LibraryContext context)
    {
        // Применяем миграции, если база не создана
        context.Database.Migrate();

        // Если книги уже есть, ничего не делаем
        if (context.Books.Any()) return;

        var books = new List<Book>
        {
            new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Genre = "Роман", Isbn = "978-5-04-116123-4", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780140447934-L.jpg" },
            new Book { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, Genre = "Роман", Isbn = "978-5-04-118584-1", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780140449136-L.jpg" },
            new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Genre = "Фантастика", Isbn = "978-5-04-111221-1", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780143108276-L.jpg" },
            new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949, Genre = "Фантастика", Isbn = "978-5-17-118093-8", CoverImageUrl = "https://cdn.ast.ru/v2/ASE000000000866665/COVER/cover1__w410.jpg" },
            new Book { Title = "Убийство в «Восточном экспрессе»", Author = "Агата Кристи", Year = 1934, Genre = "Детектив", Isbn = "978-5-04-098231-1", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780062073495-L.jpg" },
            new Book { Title = "Шерлок Холмс: Полное собрание", Author = "Артур Конан Дойл", Year = 1887, Genre = "Детектив", Isbn = "978-5-04-103891-5", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780553328257-L.jpg" },
            new Book { Title = "Гарри Поттер и философский камень", Author = "Дж. К. Роулинг", Year = 1997, Genre = "Фэнтези", Isbn = "978-5-389-07435-4", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780747532699-L.jpg" },
            new Book { Title = "Властелин колец", Author = "Дж. Р. Р. Толкин", Year = 1954, Genre = "Фэнтези", Isbn = "978-5-17-095663-3", CoverImageUrl = "https://www.moscowbooks.ru/image/book/702/orig/i702816.jpg?cu=20201021125501" },
            new Book { Title = "Краткая история времени", Author = "Стивен Хокинг", Year = 1988, Genre = "Научная литература", Isbn = "978-5-17-102246-7", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780553380163-L.jpg" },
            new Book { Title = "Сапиенс. Краткая история человечества", Author = "Юваль Ной Харари", Year = 2011, Genre = "История", Isbn = "978-5-04-100564-9", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg" },
            new Book { Title = "Дюна", Author = "Фрэнк Герберт", Year = 1965, Genre = "Фантастика", Isbn = "978-5-17-118081-0", CoverImageUrl = "https://covers.openlibrary.org/b/isbn/9780441172719-L.jpg" }
        };

        context.Books.AddRange(books);
        context.SaveChanges();
    }
}