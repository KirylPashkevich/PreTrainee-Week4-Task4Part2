
using Microsoft.EntityFrameworkCore;
using Task4Part1.Models;
using Task4Part1.Storage;
using Task4Part1.Services;
namespace Task4Part1.Services
{
  
        public class AuthorService : IAuthorService
        {
            private readonly LibraryContext _context;

            public AuthorService(LibraryContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
            {
                return await _context.Authors.ToListAsync();
            }

            public async Task<Author?> GetAuthorByIdAsync(int id)
            {
                return await _context.Authors.FindAsync(id);
            }

            public async Task<Author> AddAuthorAsync(Author author)
            {
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();
                return author;
            }

            public async Task UpdateAuthorAsync(Author author)
            {
                _context.Entry(author).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAuthorAsync(int id)
            {
                var author = await _context.Authors.FindAsync(id);
                if (author != null)
                {
                    _context.Authors.Remove(author);
                    await _context.SaveChangesAsync();
                }
            }

            public async Task<IEnumerable<Author>> GetAuthorsWithBookCountAsync()
            {
                return await _context.Authors
                    .Include(a => a.Books)
                    .ToListAsync();
            }

            public async Task<Author?> FindAuthorByNameAsync(string name)
            {
                return await _context.Authors.FirstOrDefaultAsync(a => a.Name.Contains(name));
            }
        }
    }
