using Microsoft.AspNetCore.Mvc;

namespace DemoAPI.Features.Products;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _repository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        
        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Product name is required.");
        }

        if (request.Price < 0)
        {
            return BadRequest("Product price cannot be negative.");
        }

        var productId = await _repository.CreateAsync(request);
        var product = await _repository.GetByIdAsync(productId);
        
        return CreatedAtAction(nameof(GetProduct), new { id = productId }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Product name is required.");
        }

        if (request.Price < 0)
        {
            return BadRequest("Product price cannot be negative.");
        }

        var exists = await _repository.GetByIdAsync(id);
        if (exists == null)
        {
            return NotFound();
        }

        var updated = await _repository.UpdateAsync(id, request);
        
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var exists = await _repository.GetByIdAsync(id);
        if (exists == null)
        {
            return NotFound();
        }

        var deleted = await _repository.DeleteAsync(id);
        
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}