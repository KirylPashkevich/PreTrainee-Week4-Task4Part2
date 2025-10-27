using Microsoft.AspNetCore.Mvc;
using Task4Part1.Storage;
using Task4Part1.Models;
using Microsoft.EntityFrameworkCore;

namespace Task4Part1.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase 
    {
        private readonly LibraryContext _context;

        public AuthorsController(LibraryContext context)
        {
            _context = context;
        }
      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAllAuthors()
        {
            var authors = await _context.Authors
                .Include(a => a.Books)
                .ToListAsync();
            return Ok(authors);
        }

       
        [HttpGet("{id}")]
        public async Task<ActionResult<Author>> GetAuthorById(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null)
            {
                
                return NotFound();
            }

            return Ok(author);
        }

       
        [HttpPost]
        public async Task<ActionResult<Author>> CreateAuthor([FromBody] Author newAuthor)
        {
            _context.Authors.Add(newAuthor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuthorById), new { id = newAuthor.Id }, newAuthor);
        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] Author updatedAuthor)
        {
            var existingAuthor = await _context.Authors.FindAsync(id);

            if (existingAuthor == null)
            {
                return NotFound();
            }
            
            existingAuthor.Name = updatedAuthor.Name;
            existingAuthor.DateOfBirth = updatedAuthor.DateOfBirth;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var authorToRemove = await _context.Authors.FindAsync(id);

            if (authorToRemove == null)
            {
                return NotFound();
            }

            // Проверяем, есть ли связанные книги
            var hasBooks = await _context.Books.AnyAsync(b => b.AuthorId == id);
            if (hasBooks)
            {
                return Conflict($"Невозможно удалить автора с Id {id}, так как у него есть связанные книги.");
            }

            _context.Authors.Remove(authorToRemove);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}