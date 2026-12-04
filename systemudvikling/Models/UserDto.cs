namespace systemudvikling.Models
{
	public sealed class UserDto
	{
		public int Id { get; }
		public string Username { get; }
		public string? PasswordHash { get; }
		public int? RoleId { get; }
		public string? RoleName { get; }

		public UserDto(int id, string username, string? passwordHash, int? roleId, string? roleName)
		{
			Id = id;
			Username = username;
			PasswordHash = passwordHash;
			RoleId = roleId;
			RoleName = roleName;
		}
	}
}
