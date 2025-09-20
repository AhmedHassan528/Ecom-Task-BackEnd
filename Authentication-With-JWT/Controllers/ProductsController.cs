using Authentication_With_JWT.Models.EcomModels;
using Authentication_With_JWT.Services.EcomServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Authentication_With_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var created = await _service.CreateAsync(product);
            var products = await _service.GetAllAsync();
            return Ok(new
            {
                message = "Product created successfully.",
                products = products
            });
        }

        [HttpGet("{productCode}")]
        public async Task<IActionResult> Get(string productCode)
        {
            var product = await _service.GetByCodeAsync(productCode);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        // PUT: api/products/{productCode}
        [HttpPut("{productCode}")]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(string productCode, [FromForm] Product updatedProduct)
        {
            var product = await _service.UpdateAsync(productCode, updatedProduct);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        // DELETE: api/products/{productCode}
        [HttpDelete("{productCode}")]
        [Authorize]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(string productCode)
        {
            var result = await _service.DeleteAsync(productCode);
            if (!result)
                return NotFound(new { message = "Product not found" });

            return Ok(new { message = "Product deleted successfully" });
        }

    }
}
