using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetByProductCodeAsync(string productCode);

        Task<IEnumerable<Product>> GetActiveProductsAsync();
    }
}