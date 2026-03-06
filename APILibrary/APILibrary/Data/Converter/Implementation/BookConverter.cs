using APILibrary.Data.Converter.Contract;
using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;

namespace APILibrary.Data.Converter.Implementation
{
    public class BookConverter : IParser<BookDTO, Book>, IParser<Book, BookDTO>
    {
        public Book Parse(BookDTO origin)
        {
            if (origin is null) return null;

            return new Book
            {
                Id = origin.Id,
                Title = origin.Title,
                NameAuthor = origin.NameAuthor,
                Category = origin.Category,
                LaunchDate = origin.LaunchDate,
                Price = origin.Price
            };

        }

        public BookDTO Parse(Book origin)
        {
            if (origin is null) return null;

            return new BookDTO
            {
                Id = origin.Id,
                Title = origin.Title,
                NameAuthor = origin.NameAuthor,
                Category = origin.Category,
                LaunchDate = origin.LaunchDate,
                Price = origin.Price
            };

        }

        public List<Book> ParseList(List<BookDTO> origin)
        {
            if (origin is null) return null;

            return origin.Select(item => Parse(item)).ToList();
        }

        public List<BookDTO> ParseList(List<Book> origin)
        {
            if (origin is null) return null;

            return origin.Select(item => Parse(item)).ToList();
        }
    }
}
