using Ap.Domain.Entities.Education;
using Ap.Domain.Interfaces.Education;
using Ap.Infrastructure.Data;
using Ap.Infrastructure.Data.ApContext;
using Microsoft.EntityFrameworkCore;


namespace Ap.Infrastructure.Repositories.Education
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Category>> GetCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .Where(p => p.Id == categoryId && !p.IsDeleted)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Category>> GetCategoryByName(string termName, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .Where(p => !p.IsDeleted && (p.Name.Contains(termName) || p.Description.Contains(termName)))
                .OrderByDescending(p => new { p.CreatedDate, p.Name })
                .ToListAsync(cancellationToken);
        }
    }
}
