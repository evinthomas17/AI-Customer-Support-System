
using AITicket.Models.DTOs.Product;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // POST: api/Product
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(
            [FromBody] CreateProductDto dto)
        {
            try
            {
                var product = await _productService.CreateProductAsync(dto);

                return CreatedAtAction(
                    nameof(GetProductById),
                    new { productId = product.ProductId },
                    product);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // GET: api/Product
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();

            return Ok(products);
        }

        // GET: api/Product/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveProducts()
        {
            var products = await _productService.GetActiveProductsAsync();

            return Ok(products);
        }

        // GET: api/Product/{productId}
        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product =
                await _productService.GetProductByIdAsync(productId);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }

        // PUT: api/Product/{productId}
        [HttpPut("{productId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(
            int productId,
            [FromBody] UpdateProductDto dto)
        {
            try
            {
                var product =
                    await _productService.UpdateProductAsync(productId, dto);

                if (product == null)
                    return NotFound(new { message = "Product not found." });

                return Ok(product);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PATCH: api/Product/{productId}/activate
        [HttpPatch("{productId:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateProduct(int productId)
        {
            var activated =
                await _productService.ActivateProductAsync(productId);

            if (!activated)
                return NotFound(new { message = "Product not found." });

            return Ok(new
            {
                message = "Product activated successfully."
            });
        }

        // PATCH: api/Product/{productId}/deactivate
        [HttpPatch("{productId:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateProduct(int productId)
        {
            var deactivated =
                await _productService.DeactivateProductAsync(productId);

            if (!deactivated)
                return NotFound(new { message = "Product not found." });

            return Ok(new
            {
                message = "Product deactivated successfully."
            });
        }
    }
}
