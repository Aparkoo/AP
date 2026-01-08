using Ap.Domain.Entities.Education;


namespace Ap.Domain.Interfaces.Education
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {

        Task<IReadOnlyList<Category>> GetCategoryAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Category>> GetCategoryByName(string termName, CancellationToken cancellationToken = default);
    }
}
