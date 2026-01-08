using Ap.Domain.Interfaces.Education;

namespace Ap.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Generic repository access
        IGenericRepository<T> Repository<T>() where T : class;

        // Specific repositories (if needed)
        IProductRepository ProductRepository { get; }
        ICategoryRepository CategoryRepository { get; }

        // Save changes
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Transaction management
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        // Execute in transaction
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);

        // Health check
        //Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
    }
}