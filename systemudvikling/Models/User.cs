namespace systemudvikling.Models
{
	public class User
	{
		public int Id { get; set; }

		public string Username { get; set; } = string.Empty;

		public int? RoleId { get; set; }

		public string? RoleName { get; set; }

		public int? TableId { get; set; }
	}

	public sealed record CreateUserModel(string Username, string Password);
}
