using Repository_UnitOfWork_Specification.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification.Interfaces
{
    internal interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByName(string name);
    }
}
