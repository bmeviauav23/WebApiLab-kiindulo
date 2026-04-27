using Microsoft.EntityFrameworkCore;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Dal;
using WebApiLab.Bll.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace WebApiLab.Bll.Services;

public class ProductService(AppDbContext context, IMapper mapper) : IProductService
{
    public Product GetProduct(int productId)
    {
        throw new NotImplementedException();
    }

    public List<Product> GetProducts()
    {
        return context.Products
            .ProjectTo<Product>(mapper.ConfigurationProvider)
            .ToList();
    }

    public Product InsertProduct(Product newProduct)
    {
        throw new NotImplementedException();
    }

    public Product UpdateProduct(int productId, Product updatedProduct)
    {
        throw new NotImplementedException();
    }

    public void DeleteProduct(int productId)
    {
        throw new NotImplementedException();
    }
}
