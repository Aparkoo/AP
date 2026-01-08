using Ap.Domain.Entities.Education;
using Ap.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Ap.Application.Services
{
    public class ProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            var productRepository = _unitOfWork.Repository<Product>();
            return await productRepository.ListAllAsync(cancellationToken);
        }

        public async Task<Product?> GetProductByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var productRepository = _unitOfWork.Repository<Product>();
            return await productRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productRepository = _unitOfWork.Repository<Product>();
                var result = await productRepository.AddAsync(product);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task DeleteProductAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productRepository = _unitOfWork.Repository<Product>();

                var productAny = await productRepository.ListAsync(predicate);

                await productRepository.DeleteRangeAsync(productAny);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async void UpdateProductAsync(List<Product> productList)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productRepository = _unitOfWork.Repository<Product>();

                await productRepository.UpdateRangeAsync(productList);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}