using AutoMapper;
using AutoMapper.QueryableExtensions;

using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Dal;

namespace WebApiLab.Bll.Services;

public class ProductService(AppDbContext context, IMapper mapper) : IProductService
{
    public Product GetProduct(int productId)
    {
        return context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .SingleOrDefault(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található a termék", productId);
    }

    public List<Product> GetProducts()
    {
        var products = context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .ToList();
        return products;
    }

    public Product InsertProduct(ProductRequest newProduct)
    {
        var efProduct = new Dal.Entities.Product
        {
            Name = newProduct.Name,
            UnitPrice = newProduct.UnitPrice,
            ShipmentRegion = newProduct.ShipmentRegion,
            CategoryId = newProduct.CategoryId,
        };
        context.Products.Add(efProduct);
        context.SaveChanges();
        return GetProduct(efProduct.Id);
    }

    public Product UpdateProduct(int productId, ProductRequest updatedProduct)
    {
        var efProduct = context.Products.SingleOrDefault(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található a termék", productId);

        efProduct.Name = updatedProduct.Name;
        efProduct.UnitPrice = updatedProduct.UnitPrice;
        efProduct.ShipmentRegion = updatedProduct.ShipmentRegion;
        
        context.SaveChanges();
        return GetProduct(efProduct.Id);
    }

    public void DeleteProduct(int productId)
    {
        var efProduct = context.Products.SingleOrDefault(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található a termék", productId);
        context.Products.Remove(efProduct);
        context.SaveChanges();
    }
}
