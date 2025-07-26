using Repository_UnitOfWork_Specification.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification.Interfaces
{
    internal interface IRepository<TEntity> 
        where TEntity : EntityBase
    {
        void Add(TEntity entity);

        void AddRange(IEnumerable<TEntity> entities);

        void Delete(TEntity entity);

        Task<List<TEntity>> GetListAsync();

        Task<TEntity?> GetByIdAsync(int id);
    }
}
