using Ap.Application.DTOs;
using Ap.Application.Interface;
using Ap.Domain.Entities.Education;
using Ap.Domain.Interfaces;
using AutoMapper;


namespace Ap.Application.Services
{
    public class ProductService: IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            var prodList = await _unitOfWork.ProductRepository.ListAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(prodList);
        }

        public async Task<IEnumerable<ProductDto>> GetProductByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            //var productRepository = _unitOfWork.Repository<Product>();
            //return await productRepository.GetByIdAsync(id, cancellationToken);

            var prodList = await _unitOfWork.ProductRepository.GetProductWithCategoryAsync(id, cancellationToken);
            return _mapper.Map<IEnumerable<ProductDto>>(prodList);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto product)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //var productRepository = _unitOfWork.Repository<Product>();

                var result = await _unitOfWork.ProductRepository.AddAsync(_mapper.Map<Product>(product));

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return _mapper.Map<ProductDto>(result);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task DeleteProductAsync(ProductDto product)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //var productRepository = _unitOfWork.Repository<Product>();

                await _unitOfWork.ProductRepository.DeleteAsync(_mapper.Map<Product>(product));

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task DeleteProductAsync(IEnumerable<ProductDto> products)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //var productRepository = _unitOfWork.Repository<Product>();

                await _unitOfWork.ProductRepository.DeleteRangeAsync(_mapper.Map<IEnumerable<Product>>(products));

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async void UpdateProductAsync(List<ProductDto> productList)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //var productRepository = _unitOfWork.Repository<Product>();

                await _unitOfWork.ProductRepository.UpdateRangeAsync(_mapper.Map<IEnumerable<Product>>(productList));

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