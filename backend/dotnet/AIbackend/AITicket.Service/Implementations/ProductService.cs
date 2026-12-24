
using AITicket.Models.DTOs.Product;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto)
        {
            string productCode = dto.ProductCode.Trim();

            var existingProduct = await _productRepository
                .GetByProductCodeAsync(productCode);

            if (existingProduct != null)
                throw new InvalidOperationException("A product with this code already exists.");

            var product = new Product
            {
                ProductName = dto.ProductName.Trim(),
                ProductCode = productCode,
                Description = dto.Description?.Trim(),
                Version = dto.Version?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            return product == null ? null : MapToDto(product);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.Select(MapToDto);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetActiveProductsAsync()
        {
            var products = await _productRepository.GetActiveProductsAsync();

            return products.Select(MapToDto);
        }

        public async Task<ProductResponseDto?> UpdateProductAsync(
            int productId,
            UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null)
                return null;

            string productCode = dto.ProductCode.Trim();

            var existingProduct = await _productRepository
                .GetByProductCodeAsync(productCode);

            if (existingProduct != null && existingProduct.ProductId != productId)
                throw new InvalidOperationException("A product with this code already exists.");

            product.ProductName = dto.ProductName.Trim();
            product.ProductCode = productCode;
            product.Description = dto.Description?.Trim();
            product.Version = dto.Version?.Trim();

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<bool> ActivateProductAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null)
                return false;

            product.IsActive = true;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateProductAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null)
                return false;

            product.IsActive = false;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();

            return true;
        }

        private static ProductResponseDto MapToDto(Product product)
        {
            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                Description = product.Description,
                Version = product.Version,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
        }
    }
}
