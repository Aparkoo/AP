using Ap.Domain.Entities.Education;


namespace Ap.Domain.Interfaces.Education
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        // Custom product-specific methods
        Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
        
        Task<Product?> GetProductWithCategoryAsync(long productId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default);

        Task<decimal> GetTotalStockValueAsync(CancellationToken cancellationToken = default);
    }
}