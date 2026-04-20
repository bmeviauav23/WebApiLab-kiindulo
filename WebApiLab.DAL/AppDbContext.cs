using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;

using WebApiLab.Dal.Entities;

namespace WebApiLab.Dal;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=NEPTUN;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False")
            .LogTo(Console.WriteLine, LogLevel.Debug);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .Property(c => c.Name)
            .HasMaxLength(15)
            .IsRequired();

        modelBuilder.Entity<Category>().HasData(
            new Category() { Name = "Ital", Id = 1 }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product() { Name = "Sör", Id = 1, UnitPrice = 350, CategoryId = 1, ShipmentRegion = ShipmentRegion.Asia },
            new Product() { Name = "Bor", Id = 2, UnitPrice = 1550, CategoryId = 1 },
            new Product() { Name = "Tej", Id = 3, UnitPrice = 460, CategoryId = 1 },
            new Product()
            {
                Id = 4,
                Name = "Whiskey",
                UnitPrice = 960,
                CategoryId = 1,
                ShipmentRegion = ShipmentRegion.Australia
            },
            new Product()
            {
                Id = 5,
                Name = "Rum",
                UnitPrice = 960,
                CategoryId = 1,
                ShipmentRegion = ShipmentRegion.Eu | ShipmentRegion.NorthAmerica
            }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, OrderDate = new DateTime(2024, 02, 01) }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, Quantity = 2, UnitPrice = 300, OrderId = 1, ProductId = 1 },
            new OrderItem { Id = 2, Quantity = 1, UnitPrice = 1550, OrderId = 1, ProductId = 2 }
        );

        modelBuilder.Entity<Product>()
            .HasMany(p => p.Orders)
            .WithMany(o => o.Products)
            .UsingEntity<OrderItem>(
                j => j
                    .HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Restrict),
                j => j
                    .HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId),
                j =>
                {
                    j.HasKey(oi => oi.Id);
                });

        modelBuilder
            .Entity<Product>()
            .Property(e => e.ShipmentRegion)
            .HasConversion(new EnumToStringConverter<ShipmentRegion>());
    }


    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
}


//Csak a kontroller  generálás idejére kommentezd vissza! Ne maradjon a kódban véglegesen.
//DbContextOptions<>-t váró DbContext konstruktor szükséges!
//Megkerülő megoldás ehhez: https://github.com/dotnet/Scaffolding/issues/1765
//public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
//{
//    public AppDbContext CreateDbContext(string[] args)
//    {
//        var builder = new DbContextOptionsBuilder<AppDbContext>();
//        builder.UseSqlServer("dummy");
//        return new AppDbContext(builder.Options);
//    }
//}
