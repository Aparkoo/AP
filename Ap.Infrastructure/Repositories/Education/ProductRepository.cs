using Ap.Domain.Entities.Education;
using Ap.Domain.Interfaces.Education;
using Ap.Infrastructure.Data;
using Ap.Infrastructure.Data.ApContext;
using Microsoft.EntityFrameworkCore;


namespace Ap.Infrastructure.Repositories.Education
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId && !p.IsDeleted && p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
        }


        public async Task<Product?> GetProductWithCategoryAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted, cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Where(p => !p.IsDeleted && p.IsActive &&
                    (p.Name.Contains(searchTerm) ||
                     p.Description.Contains(searchTerm) ||
                     p.Code.Contains(searchTerm)))
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<decimal> GetTotalStockValueAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Where(p => !p.IsDeleted && p.IsActive)
                .SumAsync(p => p.StockQuantity * p.Price, cancellationToken);
        }
    }
}
