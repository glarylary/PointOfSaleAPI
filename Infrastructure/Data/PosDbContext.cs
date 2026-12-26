using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;


namespace Infrastructure.Data
{
    public class PosDbContext(DbContextOptions<PosDbContext> options)
        : IdentityDbContext<User>(options)
    {
        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
    }
}
