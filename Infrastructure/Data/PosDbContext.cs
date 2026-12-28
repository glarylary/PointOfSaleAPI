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
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ReceiptItem>()
                .HasOne(ri => ri.Item)
                .WithMany()
                .HasForeignKey(ri => ri.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Item>()
                .HasIndex(i => i.Barcode)
                .IsUnique();
        }


        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
    }
}
