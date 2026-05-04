namespace WebApiLab.Dal.Entities;

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public ShipmentRegion ShipmentRegion { get; set; }
    public byte[] RowVersion { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; } = [];
    public ICollection<Order> Orders { get; } = [];
}

