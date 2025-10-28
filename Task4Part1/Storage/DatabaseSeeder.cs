using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Task4Part1.Storage; 
using Task4Part1.Models;

namespace Task4Part1.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();

               
                if (context.Database.GetPendingMigrations().Any())
                {
                    await context.Database.MigrateAsync();
                }

              
                if (await context.Authors.AnyAsync())
                {
                    return; 
                }

              
                var authors = new List<Author>
                {
                    new Author { Name = "Джордж Оруэлл", DateOfBirth = new DateTime(1903, 6, 25) },
                    new Author { Name = "Джейн Остин", DateOfBirth = new DateTime(1775, 12, 16) },
                    new Author { Name = "Лев Толстой", DateOfBirth = new DateTime(1828, 9, 9) }
                };

                context.Authors.AddRange(authors);
                await context.SaveChangesAsync();

     
                var orwell = await context.Authors.FirstOrDefaultAsync(a => a.Name == "Джордж Оруэлл");
                var austen = await context.Authors.FirstOrDefaultAsync(a => a.Name == "Джейн Остин");
                var tolstoy = await context.Authors.FirstOrDefaultAsync(a => a.Name == "Лев Толстой");

             
                var books = new List<Book>
                {
                    new Book { Title = "1984", PublishedYear = 1949, AuthorId = orwell.Id },
                    new Book { Title = "Скотный двор", PublishedYear = 1945, AuthorId = orwell.Id },
                    new Book { Title = "Гордость и предубеждение", PublishedYear = 1813, AuthorId = austen.Id },
                    new Book { Title = "Война и мир", PublishedYear = 1869, AuthorId = tolstoy.Id },
                    new Book { Title = "Анна Каренина", PublishedYear = 1877, AuthorId = tolstoy.Id }
                };

                context.Books.AddRange(books);
                await context.SaveChangesAsync();
            }
        }
    }
}