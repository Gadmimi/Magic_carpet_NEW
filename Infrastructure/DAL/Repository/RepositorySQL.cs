using Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class RepositorySQL<T> : IRepository<T> where T : class
    {
        private readonly DbContext _db;
        private readonly DbSet<T> _set;

        public RepositorySQL(DbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public List<T> GetList() => _set.ToList();
        public T GetItem(int id) => _set.Find(id);
        public void Create(T item) => _set.Add(item);
        public void Update(T item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var e = _set.Find(id);
            if (e != null) _set.Remove(e);
        }
    }
}
