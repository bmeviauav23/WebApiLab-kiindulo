using Microsoft.AspNetCore.Mvc;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;

namespace WebApiLab.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService)
    : ControllerBase
{
    // GET: api/<ProductController>
    [HttpGet]
    public async Task<IEnumerable<Product>> Get()
    {
        return await productService.GetProductsAsync();
    }

    // GET api/product/5
    [HttpGet("{id}")]
    public async Task<Product> Get(int id)
    {
        return await productService.GetProductAsync(id);

    }

    // POST api/<ProductController>
    [HttpPost]
    public async Task<ActionResult<Product>> Post([FromBody] NewProductRequest newProduct)
    {
        var p = await productService.InsertProductAsync(newProduct);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    // PUT api/product/5
    [HttpPut("{id}")]
    public async Task<Product> Put(int id, [FromBody] NewProductRequest p)
    {
        return await productService.UpdateProductAsync(id, p);
    }

    // DELETE api/<ProductController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await productService.DeleteProductAsync(id);
        return NoContent();
    }
}
