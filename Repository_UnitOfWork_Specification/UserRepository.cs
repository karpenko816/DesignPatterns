using Microsoft.EntityFrameworkCore;
using Repository_UnitOfWork_Specification.Abstractions;
using Repository_UnitOfWork_Specification.Entities;
using Repository_UnitOfWork_Specification.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification
{
    internal class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(MyDbContext myDbContext)
            : base(myDbContext) { }

        public Task<User?> GetByName(string name)
        {
            return _dbSet.FirstOrDefaultAsync(x => x.UserName == name);
        }
    }
}
