using Microsoft.AspNetCore.Mvc;
using Task4Part1.Storage;
using Task4Part1.Models;
using Microsoft.EntityFrameworkCore;

namespace Task4Part1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly LibraryContext _context;

        public AnalyticsController(LibraryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить всех авторов с количеством их книг
        /// </summary>
        [HttpGet("authors-with-book-count")]
        public async Task<ActionResult<IEnumerable<object>>> GetAuthorsWithBookCount()
        {
            var authorsWithBookCount = await _context.Authors
                .Select(a => new
                {
                    Id = a.Id,
                    Name = a.Name,
                    DateOfBirth = a.DateOfBirth,
                    BookCount = a.Books.Count()
                })
                .ToListAsync();

            return Ok(authorsWithBookCount);
        }

        /// <summary>
        /// Получить книги, опубликованные после 2015 года
        /// </summary>
        [HttpGet("books-after-2015")]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooksAfter2015()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Where(b => b.PublishedYear > 2015)
                .OrderBy(b => b.PublishedYear)
                .ToListAsync();

            return Ok(books);
        }

        /// <summary>
        /// Найти авторов по имени (содержит подстроку)
        /// </summary>
        [HttpGet("authors/search-contains")]
        public async Task<ActionResult<IEnumerable<Author>>> SearchAuthorsByNameContains([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Параметр name не может быть пустым");
            }

            var authors = await _context.Authors
                .Include(a => a.Books)
                .Where(a => a.Name.Contains(name))
                .ToListAsync();

            return Ok(authors);
        }

        /// <summary>
        /// Найти авторов по имени (начинается с подстроки)
        /// </summary>
        [HttpGet("authors/search-starts-with")]
        public async Task<ActionResult<IEnumerable<Author>>> SearchAuthorsByNameStartsWith([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Параметр name не может быть пустым");
            }

            var authors = await _context.Authors
                .Include(a => a.Books)
                .Where(a => a.Name.StartsWith(name))
                .ToListAsync();

            return Ok(authors);
        }
    }
}

