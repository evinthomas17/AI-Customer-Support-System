
using AITicket.Models.DTOs.Product;

namespace AITicket.Service.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto);

        Task<ProductResponseDto?> GetProductByIdAsync(int productId);

        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

        Task<IEnumerable<ProductResponseDto>> GetActiveProductsAsync();

        Task<ProductResponseDto?> UpdateProductAsync(int productId, UpdateProductDto dto);

        Task<bool> ActivateProductAsync(int productId);

        Task<bool> DeactivateProductAsync(int productId);
    }
}
