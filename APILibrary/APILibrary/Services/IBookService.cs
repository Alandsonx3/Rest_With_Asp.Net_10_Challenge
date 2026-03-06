using APILibrary.Domain.Entities;

namespace APILibrary.Services
{
    public interface IBookService
    {
        public Book Create(Book book);
        public Book FindById(long id);
        public Book Update(Book book);
        public bool Delete(long id);
        public List<Book> FindAll();
    }
}
