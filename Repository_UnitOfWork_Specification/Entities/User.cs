using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification.Entities
{
    internal class User
        : EntityBase
    {
        public User(int id, string userName) 
        {
            Id = id;
            UserName = userName;
        }

        public string UserName { get; set; }

    }
}
