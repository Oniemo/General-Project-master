using Microsoft.AspNetCore.Mvc;
using test2.Api.Services;
using test2.Shared.Dtos;

namespace test2.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            return await _productService.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return product;
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(SaveProductDto dto)
        {
            var product = await _productService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SaveProductDto dto)
        {
            if (!await _productService.UpdateAsync(id, dto))
                return NotFound();

            return NoContent();
        }

        [HttpDelete]
public async Task<IActionResult> Clear()
{
    await _productService.ClearAsync();
    return NoContent();
}

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _productService.DeleteAsync(id))
                return NotFound();

            return NoContent();
        }
    }
}
