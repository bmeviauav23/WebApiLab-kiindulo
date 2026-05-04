using System.ComponentModel.DataAnnotations;
using WebApiLab.Dal.Entities;

namespace WebApiLab.Bll.Dtos
{
    public record Category(int Id, string Name);

    public record Order(int Id, DateTime OrderDate);

    public record Product
    {
        public int Id { get; init; }

        public string Name { get; init; } = null!;
        public decimal UnitPrice { get; init; }
        public ShipmentRegion ShipmentRegion { get; init; }
        public byte[] RowVersion { get; set; }

        public int CategoryId { get; init; }
        public Category Category { get; init; } = null!;

        public List<Order> Orders { get; init; } = null!;
    }

    public record NewProductRequest
    {
        [Required(ErrorMessage = "Product name is required", AllowEmptyStrings = false)]
        public string Name { get; init; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Unit price must be positive")]
        public decimal UnitPrice { get; init; }

        [Required]
        public byte[] RowVersion { get; set; }

        public ShipmentRegion ShipmentRegion { get; init; }

        public int CategoryId { get; init; }
    }
}