using Microsoft.EntityFrameworkCore.Storage;
using Repository_UnitOfWork_Specification.Abstractions;
using Repository_UnitOfWork_Specification.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification
{
    internal class MyUnitOfWork : UnitOfWork, IMyUnitOfWork
    {
        public MyUnitOfWork(MyDbContext myDbContext)
            : base(myDbContext) { }

        public Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return _dbContext.Database.BeginTransactionAsync();
        }
    }
}
