using Microsoft.AspNetCore.Mvc;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Dtos;

namespace WebApiLab.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public IEnumerable<Product> GetProducts()
    {
        return productService.GetProducts();
    }

    [HttpGet("{id}")]
    public Product GetProductById(int id)
    {
        return productService.GetProduct(id);
    }
}
