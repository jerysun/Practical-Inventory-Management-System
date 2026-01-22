using IMS.CoreBusiness;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class IMSContext : DbContext
{
    public IMSContext(DbContextOptions<IMSContext> options) : base(options) { }

    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductInventory> ProductInventories { get; set; }
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
    public DbSet<ProductTransaction> ProductTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductInventory>().HasKey(pi => new { pi.ProductId, pi.InventoryId });//combination, compound key

        modelBuilder.Entity<ProductInventory>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.ProductInventories)
            .HasForeignKey(pi => pi.ProductId);

        modelBuilder.Entity<ProductInventory>()
            .HasOne(pi => pi.Inventory)
            .WithMany(i => i.ProductInventories)
            .HasForeignKey(pi => pi.InventoryId);

        modelBuilder.Entity<Inventory>()
            .Property(i => i.Price)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<InventoryTransaction>()
            .Property(it => it.UnitPrice)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<ProductTransaction>()
            .Property(pt => pt.UnitPrice)
            .HasColumnType("decimal(18, 2)");

        //seeding data
        modelBuilder.Entity<Inventory>().HasData(
            new Inventory() { InventoryId = 1, InventoryName = "Bike Seat", Quantity = 10, Price = 2 },
            new Inventory() { InventoryId = 2, InventoryName = "Bike Body", Quantity = 10, Price = 15 },
            new Inventory() { InventoryId = 3, InventoryName = "Bike Wheel", Quantity = 20, Price = 8 },
            new Inventory() { InventoryId = 4, InventoryName = "Bike Pedal", Quantity = 20, Price = 1 }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product() { ProductId = 1, ProductName = "Bike", Quantity = 10, Price = 150 },
            new Product() { ProductId = 2, ProductName = "Car", Quantity = 10, Price = 25000 }
        );

        modelBuilder.Entity<ProductInventory>().HasData(
            new ProductInventory { ProductId = 1, InventoryId = 1, InventoryQuantity = 1 }, // seat
            new ProductInventory { ProductId = 1, InventoryId = 2, InventoryQuantity = 1 }, // body
            new ProductInventory { ProductId = 1, InventoryId = 3, InventoryQuantity = 2 }, //wheels
            new ProductInventory { ProductId = 1, InventoryId = 4, InventoryQuantity = 2 } //pedal
        );
    }
}