using Task4Part1.Models;
using Microsoft.EntityFrameworkCore;

namespace Task4Part1.Storage
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(LibraryContext context)
        {
            // Проверяем, есть ли уже данные в базе
            if (await context.Authors.AnyAsync())
            {
                return; // Данные уже есть, не заполняем повторно
            }

            // Создаем авторов
            var authors = new List<Author>
            {
                new Author { Name = "Джордж Оруэлл", DateOfBirth = new DateTime(1903, 6, 25) },
                new Author { Name = "Джейн Остин", DateOfBirth = new DateTime(1775, 12, 16) },
                new Author { Name = "Лев Толстой", DateOfBirth = new DateTime(1828, 9, 9) }
            };

            context.Authors.AddRange(authors);
            await context.SaveChangesAsync();

            // Создаем книги
            var books = new List<Book>
            {
                new Book { Title = "1984", PublishedYear = 1949, AuthorId = 1 },
                new Book { Title = "Скотный двор", PublishedYear = 1945, AuthorId = 1 },
                new Book { Title = "Гордость и предубеждение", PublishedYear = 1813, AuthorId = 2 },
                new Book { Title = "Война и мир", PublishedYear = 1869, AuthorId = 3 },
                new Book { Title = "Анна Каренина", PublishedYear = 1877, AuthorId = 3 }
            };

            context.Books.AddRange(books);
            await context.SaveChangesAsync();
        }
    }
}
