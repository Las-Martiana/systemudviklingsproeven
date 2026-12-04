using systemudvikling.Models;
using systemudvikling.Repositories;
namespace systemudvikling.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
    }
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;

        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }

        public Task<List<Product>> GetAllProductsAsync()
        {
            return _productRepo.GetAllProductsAsync();
        }
    }
}
