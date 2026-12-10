namespace systemudvikling.Models
{
	public class Product
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string? ImageUrl { get; set; }
		public int Price { get; set; }
		public int ProductCategoryId { get; set; }
		public List<Ingredient> Ingredients { get; set; } = new();
		public bool ContainsAlcohol { get 
			{
				foreach (Ingredient ingredient in Ingredients)
				{
					if (ingredient.ContainsAlcohol)
					{
						return true;
					}
				}
				return false;
			}
		}
	}
}
