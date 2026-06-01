using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using TourAgency.DAL.Context;
using TourAgency.DAL.Interfaces;

namespace TourAgency.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly TourAgencyContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(TourAgencyContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }

        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void Delete(int id)
        {
            T entity = GetById(id);

            if (entity != null)
            {
                Delete(entity);
            }
        }
    }
}