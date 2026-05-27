using System.ComponentModel.DataAnnotations;

using WebApiLab.Dal.Entities;

namespace WebApiLab.Bll.Dtos
{
    public record Category(int Id, string Name);

    public record Order(int Id, DateTime OrderDate);

    public record Product
    {
        public int Id { get; init; }

        public required string Name { get; init; }

        public required decimal UnitPrice { get; init; }

        public required ShipmentRegion ShipmentRegion { get; init; }

        public required int CategoryId { get; init; }
        public Category? Category { get; init; }

        public List<Order>? Orders { get; init; }
    }

    public record ProductRequest
    {
        [Required(ErrorMessage = "Product name is required.", AllowEmptyStrings = false)]
        public required string Name { get; init; }

        [Range(1, int.MaxValue, ErrorMessage = "Unit price must be higher than 0.")]
        public required decimal UnitPrice { get; init; }

        public required ShipmentRegion ShipmentRegion { get; init; }

        public required int CategoryId { get; init; }
    }
}