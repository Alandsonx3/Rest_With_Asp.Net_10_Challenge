using APILibrary.Domain.Base;
using APILibrary.Domain.Entities;

namespace APILibrary.Domain.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        public T Create(T item);
        public T FindById(long id);
        public T Update(T item);
        public bool Delete(long id);
        public List<T> FindAll();
        bool Exists(long id);
    }
}
