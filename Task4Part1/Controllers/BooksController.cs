using Microsoft.AspNetCore.Mvc;
using Task4Part1.Storage;
using Task4Part1.Models;
using Microsoft.EntityFrameworkCore;

namespace Task4Part1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .ToListAsync();
            return Ok(books); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound(); 
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book newBook)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == newBook.AuthorId);
            if (!authorExists)
            {
                return BadRequest($"Автор с Id {newBook.AuthorId} не найден."); 
            }

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book updatedBook)
        {
            var existingBook = await _context.Books.FindAsync(id);

            if (existingBook == null)
            {
                return NotFound();
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == updatedBook.AuthorId);
            if (!authorExists)
            {
                return BadRequest($"Автор с Id {updatedBook.AuthorId} не найден. Обновление невозможно.");
            }

            existingBook.Title = updatedBook.Title;
            existingBook.PublishedYear = updatedBook.PublishedYear;
            existingBook.AuthorId = updatedBook.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var bookToRemove = await _context.Books.FindAsync(id);

            if (bookToRemove == null)
            {
                return NotFound();
            }

            _context.Books.Remove(bookToRemove);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }
    }
}