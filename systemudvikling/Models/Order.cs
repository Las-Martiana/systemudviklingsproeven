namespace systemudvikling.Models
{
	public class Order
	{
		public int Id { get; set; }
		public int? UserId { get; set; }
		public bool Paid { get; set; }
		public int? StatusId { get; set; }
		public string? StatusName { get; set; }

		public int? TableId { get; set; }
		public int? TableNumber { get; set; }
		public bool? TableIsOutdoor { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }

		public bool AgeConfirmed { get; set; }
		public List<Product> Products { get; set; } = [];
	}
}
