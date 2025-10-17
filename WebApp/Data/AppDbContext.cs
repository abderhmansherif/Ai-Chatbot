using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<MessagesHistory> MessagesHistories { get; set; }

        public AppDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        { }
        
    }
}