
using InventoryManagment.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagment.Context
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Producto> Productos{get; set;}
    }
}