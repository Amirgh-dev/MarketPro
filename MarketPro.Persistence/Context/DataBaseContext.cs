using MarketPro.Application.Interfaces.Context;
using MarketPro.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketPro.Persistence.Context
{
    public class DataBaseContext : DbContext ,IDataBaseContext
    {
        public DataBaseContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserInRole> UsersInRoles { get; set; }
    }
}
