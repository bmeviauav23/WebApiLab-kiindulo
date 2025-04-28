using Microsoft.EntityFrameworkCore;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Dal;
using WebApiLab.Bll.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using WebApiLab.Bll.Exceptions;

namespace WebApiLab.Bll.Services;

public class ProductService(AppDbContext context, IMapper mapper) : IProductService
{
    public async Task<Product> GetProductAsync(int productId)
    {
        return await context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található termék", productId);
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        var products = await context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .ToListAsync();

        return products;

        //return mapper.Map<List<Product>>(products);
    }

    public async Task<Product> InsertProductAsync(Product newProduct)
    {
        var p = new Dal.Entities.Product
        {
            Name = newProduct.Name,
            ShipmentRegion = newProduct.ShipmentRegion,
            UnitPrice = newProduct.UnitPrice,
            CategoryId = newProduct.CategoryId,
        };
        context.Products.Add(p);
        await context.SaveChangesAsync();
        return await GetProductAsync(p.Id);
    }

    public async Task<Product> UpdateProductAsync(int productId, Product updatedProduct)
    {
        var p = await context.Products.SingleOrDefaultAsync(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található termék", productId);

        p.Name = updatedProduct.Name;
        p.UnitPrice = updatedProduct.UnitPrice;
        p.CategoryId = updatedProduct.CategoryId;
        p.ShipmentRegion = updatedProduct.ShipmentRegion;

        await context.SaveChangesAsync();
        return await GetProductAsync(p.Id);
    }

    public async Task DeleteProductAsync(int productId)
    {
        var p = await context.Products.SingleOrDefaultAsync(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található termék", productId);
        context.Remove(p);
        await context.SaveChangesAsync();
    }
}
