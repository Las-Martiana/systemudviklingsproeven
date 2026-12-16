using systemudvikling.Models;

namespace systemudvikling.Services
{
    /// <summary>
    /// Service definer sin eget interface til klienter.
    /// </summary>
    public interface IIngredientService
    {
        Task<List<Ingredient>> GetAllAsync();
    }
    /// <summary>
    /// Service definer selv hvilken data et repository skal kunne servere til den.
    /// </summary>
    public interface IIngredientRepository
    {
        Task<List<IngredientRecord>> GetAllAsync();
    }
    /// <summary>
    /// Service definer selv hvilken datatype den har brug for at modtage.
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="Name"></param>
    /// <param name="UnitId"></param>
    /// <param name="ContainsAlcohol"></param>
    /// <param name="Store"></param>
    /// <param name="UnitLabel">Enhedens navn og forkortelse, når de er angivet.</param>
    public record IngredientRecord(int Id, string Name, int? UnitId, bool ContainsAlcohol, IStockStore Store, string? UnitLabel);

    public class IngredientService : IIngredientService
    {
        private readonly IIngredientRepository _repo;

        public IngredientService(IIngredientRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Ingredient>> GetAllAsync()
        {
            List<IngredientRecord> data = await _repo.GetAllAsync();
            List<Ingredient> allIngredients = new();

            foreach (IngredientRecord dto in data)
            {
                allIngredients.Add(new Ingredient(
                    dto.Id,
                    dto.Name,
                    dto.UnitId,
                    dto.ContainsAlcohol,
                    dto.Store)
                {
                    UnitLabel = dto.UnitLabel
                });
            }

            return allIngredients;
        }
    }
}
