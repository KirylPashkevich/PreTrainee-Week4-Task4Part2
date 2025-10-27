using Microsoft.EntityFrameworkCore;
using Task4Part1.Models;

namespace Task4Part1.Storage
{
    public class LibraryContext: Microsoft.EntityFrameworkCore.DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связи один-ко-многим между Author и Book
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка индексов для оптимизации запросов
            modelBuilder.Entity<Author>()
                .HasIndex(a => a.Name);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.PublishedYear);

            // Настройка ограничений
            modelBuilder.Entity<Author>()
                .Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Book>()
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
