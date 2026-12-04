using systemudvikling.Models;
using systemudvikling.Repositories;

namespace systemudvikling.Services
{

    public interface IIngredientService
    {
        Task<List<Ingredient>> GetAll();
    }
    public class IngredientService : IIngredientService
    {
        private readonly IIngredientRepository _repo;

        public IngredientService(IIngredientRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Ingredient>> GetAll()
        {
            List<IngredientDto> data = await _repo.GetAll();
            List<Ingredient> allIngredients = new();

            foreach (IngredientDto dto in data)
            {
                allIngredients.Add(new Ingredient(
                    dto.Id,
                    dto.Name,
                    dto.UnitId,
                    dto.ContainsAlcohol,
                    dto.Store));
            }

            return allIngredients;
        }
    }
}
