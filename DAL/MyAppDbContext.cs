using CRUDwithWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDwithWebAPI.DAL
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) : base(options)
        { 
        
        }

        public DbSet<Product> Products { get; set; }

    }
}
