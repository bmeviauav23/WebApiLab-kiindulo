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
    public void DeleteProduct(int productId)
    {
        throw new NotImplementedException();
    }

    public Product GetProduct(int productId)
    {
        return context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .SingleOrDefault(p => p.Id == productId)
            ?? throw new EntityNotFoundException("Nem található termék", productId);
    }

    public List<Product> GetProducts()
    {
        var products = context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .ToList();

        return products;

        //return mapper.Map<List<Product>>(products);
    }

    public Product InsertProduct(Product newProduct)
    {
        throw new NotImplementedException();
    }

    public Product UpdateProduct(int productId, Product updatedProduct)
    {
        throw new NotImplementedException();
    }
}
