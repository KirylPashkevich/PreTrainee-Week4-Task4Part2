namespace Task4Part1.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public int AuthorId { get; set; }
        
        // Навигационное свойство для связи с автором
        public Author Author { get; set; } = null!;
    }
}
