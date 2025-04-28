using Microsoft.AspNetCore.Mvc;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;

namespace WebApiLab.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        return await productService.GetProductsAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProductByIdAsync(int id)
    {
        return await productService.GetProductAsync(id);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> InsertProductAsync([FromBody]Product product)
    {
        var p = await productService.InsertProductAsync(product);
        return CreatedAtAction(nameof(GetProductByIdAsync), new { id = p.Id }, p);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> UpdateProductAsync(int id, [FromBody]Product product)
    {
        return await productService.UpdateProductAsync(id, product);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProductAsync(int id)
    {
        await productService.DeleteProductAsync(id);
        return NoContent();
    }
}
