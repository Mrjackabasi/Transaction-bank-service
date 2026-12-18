using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Repositori_Implement
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly IStorage<T> _storage;
        protected List<T> _entities;

        public GenericRepository(IStorage<T>storage)
        {
            _storage = storage;
            _entities = _storage.GetAll();
            
        }
        public void Add(T entity)
        {
         _entities.Add(entity);
            _storage.save(_entities);
        }

        public void Delete(T entity)
        {
            _entities.Remove(entity);
            _storage.save(_entities);
        }

        public List<T> GetAll()
        {
            return _entities;
        }

        public void Update(T entity)
        {
            _storage.save(_entities);
        }
    }
}
