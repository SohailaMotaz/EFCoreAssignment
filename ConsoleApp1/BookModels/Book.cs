namespace ReadMoreBooks.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string ISBN { get; set; }
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public int YearPublished { get; set; }
        public bool InStock { get; set; }

        // Navigation property
        public required Author Author { get; set; }
        public required Category Category { get; set; }

        // Foreign keys
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}
