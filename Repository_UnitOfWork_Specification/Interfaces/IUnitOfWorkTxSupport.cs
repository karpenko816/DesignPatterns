using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification.Interfaces
{
    internal interface IUnitOfWorkTxSupport
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
