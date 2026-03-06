using Microsoft.EntityFrameworkCore;
using ElektrikHouse.DataContext.Entities.Models;
using System;


namespace ElektrikHouse.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }

}
