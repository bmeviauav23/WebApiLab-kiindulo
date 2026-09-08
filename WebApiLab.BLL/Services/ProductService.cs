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
            ?? throw new EntityNotFoundException("Nem található a termék", productId);
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<Product> InsertProductAsync(NewProductRequest newProduct)
    {
        var p = mapper.Map<Dal.Entities.Product>(newProduct);
        context.Products.Add(p);
        await context.SaveChangesAsync();
        return await GetProductAsync(p.Id);
    }

    public async Task<Product> UpdateProductAsync(int productId, NewProductRequest updatedProduct)
    {
        var p = await context.Products.SingleOrDefaultAsync(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található a termék", productId);
        mapper.Map(updatedProduct, p);
        // az OriginalValue-t a kliens által ismert RowVersion-re állítjuk,
        // különben a WHERE feltétel a frissen betöltött (mindig aktuális) értékkel egyezne,
        // és sosem jelezne konkurenciahibát
        context.Entry(p).Property(x => x.RowVersion).OriginalValue = updatedProduct.RowVersion;
        await context.SaveChangesAsync();
        return await GetProductAsync(p.Id);
    }

    public async Task DeleteProductAsync(int productId)
    {
        var p = await context.Products.SingleOrDefaultAsync(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található a termék", productId);
        context.Remove(p);
        await context.SaveChangesAsync();
    }
}
