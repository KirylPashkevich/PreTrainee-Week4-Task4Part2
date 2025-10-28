using System.ComponentModel.DataAnnotations;

namespace Task4Part1.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [Range(1000, 2100)] 
        public int PublishedYear { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; } 
    }
}
