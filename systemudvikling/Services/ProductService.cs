using systemudvikling.Models;
using systemudvikling.Repositories;
using static systemudvikling.Models.Product;
namespace systemudvikling.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
    }
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        private readonly IIngredientService _ingredientService;

        public ProductService(IProductRepo productRepo, IIngredientService ingredientService)
        {
            _productRepo = productRepo;
            _ingredientService = ingredientService;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            List<Ingredient> ingredients = await _ingredientService.GetAllAsync();
            List<Product> products = await _productRepo.GetAllProductsAsync();

            foreach (Product product in products)
            {
                foreach (ProductIngredient pi in product.Ingredients)
                {
                    int id = pi.Id;
                    foreach (Ingredient i in ingredients)
                    {
                        if (i.Id == id)
                        {
                            pi.Ingredient = i;
                        }
                    }
                }
            }

            return products;
        }
    }
}
