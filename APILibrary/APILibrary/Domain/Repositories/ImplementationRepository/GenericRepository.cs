using APILibrary.Domain.Base;
using APILibrary.Domain.Context;
using Microsoft.EntityFrameworkCore;

namespace APILibrary.Domain.Repositories.ImplementationRepository
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        private SQLContext _context;
        private DbSet<T> _dataset;

        public GenericRepository(SQLContext context)
        {
            _context = context;
            _dataset = context.Set<T>();
        }
        public List<T> FindAll()
        {
            return _dataset.ToList();
        }

        public T FindById(long id)
        {
            return _dataset.Find(id);
        }

        public T Create(T item)
        {
            _context.Add(item);
            _context.SaveChanges();
            return item;
        }

        public bool Delete(long id)
        {
            if (FindById(id) is null) return false;
            _context.Remove(FindById(id));
            _context.SaveChanges();

            return true;
        }

        public T Update(T item)
        {
            var existItem = FindById((int)item.Id);
            _context.Entry(existItem).CurrentValues.SetValues(item);
            _context.SaveChanges();

            return item;
        }

        public bool Exists(long id)
        {
            return _dataset.Any(e => e.Id == id);
        }
    }
}
