using APILibrary.Domain.Entities;
using APILibrary.Domain.Repositories;

namespace APILibrary.Services.ImplementationService
{
    public class BookService : IBookService
    {
        private IRepository<Book> _repositoryBook;

        public BookService(IRepository<Book> repositoryBook)
        {
            _repositoryBook = repositoryBook;
        } 

        public Book Create(Book book)
        {
            _repositoryBook.Create(book);
            return book;
        }

        public bool Delete(long id)
        {
            return _repositoryBook.Delete(id);
        }

        public List<Book> FindAll()
        {
            return _repositoryBook.FindAll();
        }

        public Book FindById(long id)
        {
            return _repositoryBook.FindById(id);
        }

        public Book Update(Book book)
        {
            _repositoryBook.Update(book);
            return book;
        }
    }
}
