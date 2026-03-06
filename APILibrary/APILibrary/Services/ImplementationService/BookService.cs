using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;
using APILibrary.Domain.Repositories;
using Mapster;

namespace APILibrary.Services.ImplementationService
{
    public class BookService : IBookService
    {
        private IRepository<Book> _repositoryBook;

        public BookService(IRepository<Book> repositoryBook)
        {
            _repositoryBook = repositoryBook;
        } 
        public List<BookDTO> FindAll()
        {
            return _repositoryBook.FindAll().Adapt<List<BookDTO>>();
        }

        public BookDTO FindById(long id)
        {
            return _repositoryBook.FindById(id).Adapt<BookDTO>();
        }

        public BookDTO Create(BookDTO book)
        {
            var entity = book.Adapt<Book>();
            _repositoryBook.Create(entity);
            
            return entity.Adapt<BookDTO>();
        }

        public bool Delete(long id)
        {
            return _repositoryBook.Delete(id);
        }


        public BookDTO Update(BookDTO book)
        {
            var entity = book.Adapt<Book>();
            _repositoryBook.Update(entity);

            return entity.Adapt<BookDTO>();
        }
    }
}
