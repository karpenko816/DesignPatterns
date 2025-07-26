using Microsoft.EntityFrameworkCore;
using Repository_UnitOfWork_Specification.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_UnitOfWork_Specification
{
    internal class MyDbContext
        : DbContext
    {
        public DbSet<User> Users => Set<User>();

        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options)
        {
            
        }

        // Will not work with InMemory DB, it is just an example
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                [
                new (1, "Dick"),
                new (2, "Prick"),
                new (3, "Freak"),
                new (4, "Brick"),
                new (5, "Sick")
                ]);
        }
    }
}
