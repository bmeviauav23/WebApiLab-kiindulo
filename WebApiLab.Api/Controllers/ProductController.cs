using Microsoft.AspNetCore.Mvc;
using WebApiLab.Api.ErrorHandling;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;

namespace WebApiLab.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public class ProductController(IProductService productService)
    : ControllerBase
{
    // GET: api/<ProductController>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public async Task<IEnumerable<Product>> Get()
    {
        return await productService.GetProductsAsync();
    }

    /// <summary>
    /// Termék adatainak lekérdezése adott azonosítóval
    /// </summary>
    /// <param name="id">A lekérdezendő termék azonosítója</param>
    /// <returns>A lekérdezett termék</returns>
    [HttpGet("{id}")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    public async Task<Product> Get(int id)
    {
        return await productService.GetProductAsync(id);

    }

    // POST api/<ProductController>
    /// <summary>
    /// </summary>
    /// <param name="newProduct"></param>
    /// <returns></returns>
    /// <response code="201">Insert Successful</response>
    [HttpPost]
    [ProducesResponseType<Product>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Product>> Post([FromBody] NewProductRequest newProduct)
    {
        var p = await productService.InsertProductAsync(newProduct);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    // PUT api/product/5
    [HttpPut("{id}")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType<ConcurrencyProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Product> Put(int id, [FromBody] NewProductRequest p)
    {
        return await productService.UpdateProductAsync(id, p);
    }

    // DELETE api/<ProductController>/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Delete(int id)
    {
        await productService.DeleteProductAsync(id);
        return NoContent();
    }
}
