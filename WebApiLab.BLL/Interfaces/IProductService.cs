using WebApiLab.Bll.Dtos;

namespace WebApiLab.Bll.Interfaces;

public interface IProductService
{
    public Task<Product> GetProductAsync(int productId);
    public Task<List<Product>> GetProductsAsync();
    public Task<Product> InsertProductAsync(NewProductRequest newProduct);
    public Task<Product> UpdateProductAsync(int productId, NewProductRequest updatedProduct);
    public Task DeleteProductAsync(int productId);
}
