using Microsoft.EntityFrameworkCore;
using Repository_UnitOfWork_Specification.Entities;
using Repository_UnitOfWork_Specification.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification.Abstractions
{
    internal abstract class Repository<TEntity>
        : IRepository<TEntity> where TEntity : EntityBase
    {
        protected readonly DbSet<TEntity> _dbSet;

        protected Repository(DbContext dbContext)
        {
            _dbSet = dbContext.Set<TEntity>();
        }

        public void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            _dbSet.AddRange(entities);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public Task<TEntity?> GetByIdAsync(int id)
        {
            return _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task<List<TEntity>> GetListAsync()
        {
            return _dbSet.ToListAsync();
        }
    }
}
