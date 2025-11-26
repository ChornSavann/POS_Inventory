

using Microsoft.EntityFrameworkCore;
using POS_Inventory.Models;

namespace POS_Inventory.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor to pass options from Startup/Program
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        // Example DbSet for your AboutFormModel (or Users)
        public DbSet<Units> Units { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier>Suppliers { get; set; }
       
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
     
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Ignore(p => p.ImageFile);

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Units>().ToTable("Units");
            modelBuilder.Entity<Item>()
           .HasOne(i => i.Unit)
           .WithMany()
           .HasForeignKey(i => i.UnitId)
           .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
