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
			return await _repo.GetAll();
		}
	}
}
