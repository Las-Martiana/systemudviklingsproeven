namespace systemudvikling.Models
{
	public class Ingredient
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public int Amount { get; set; }
		public int UnitId { get; set; }
		public bool ContainsAlcohol { get; set; }

	}
}
