
using Microsoft.EntityFrameworkCore;
using Task4Part1.Models;

namespace Task4Part1.Storage
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author) 
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

         
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Jane Austen", DateOfBirth = new DateTime(1775, 12, 16) },
                new Author { Id = 2, Name = "George Orwell", DateOfBirth = new DateTime(1903, 6, 25) }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Pride and Prejudice", AuthorId = 1 },
                new Book { Id = 2, Title = "1984", AuthorId = 2 }
            );
        }
    }
}