namespace APILibrary.Data.DTO
{
    public class BookDTO
    {
        public long Id { get; set; }
        public string NameAuthor { get; set; }
        public DateTime LaunchDate { get; set; }
        public decimal Price { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
    }
}
