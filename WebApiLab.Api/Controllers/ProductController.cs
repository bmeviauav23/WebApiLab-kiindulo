using Microsoft.AspNetCore.Mvc;

using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Dtos;

namespace WebApiLab.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Product>> Get()
    {
        return productService.GetProducts();
    }

    [HttpGet("{id}")]
    public ActionResult<Product> Get(int id)
    {
        return productService.GetProduct(id);
    }

    [HttpPost]
    public ActionResult<Product> Post([FromBody] ProductRequest product)
    {
        var created = productService.InsertProduct(product);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public ActionResult<Product> Put(int id, [FromBody] ProductRequest product)
    {
        return productService.UpdateProduct(id, product);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        productService.DeleteProduct(id);
        return NoContent();
    }
}
