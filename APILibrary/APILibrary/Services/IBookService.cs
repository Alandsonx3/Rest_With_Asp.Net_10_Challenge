using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;

namespace APILibrary.Services
{
    public interface IBookService
    {
        public BookDTO Create(BookDTO book);
        public BookDTO FindById(long id);
        public BookDTO Update(BookDTO book);
        public bool Delete(long id);
        public List<BookDTO> FindAll();
    }
}
