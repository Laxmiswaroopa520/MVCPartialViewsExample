namespace PartialViewExamplee.Data
{
    using Microsoft.EntityFrameworkCore;
    using PartialViewExamplee.Models;
    using System.Collections.Generic;
    

 
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            // Tables
            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }
        }
    }

