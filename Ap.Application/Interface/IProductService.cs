using Ap.Application.DTOs;

namespace Ap.Application.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken = default);

        Task<IEnumerable<ProductDto>> GetProductByIdAsync(long id, CancellationToken cancellationToken = default);

        Task<ProductDto> CreateProductAsync(CreateProductDto product);

        Task DeleteProductAsync(ProductDto product);

        Task DeleteProductAsync(IEnumerable<ProductDto> products);

        void UpdateProductAsync(List<ProductDto> productList);
    }
}
