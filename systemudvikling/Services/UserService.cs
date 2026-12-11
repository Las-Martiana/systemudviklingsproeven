using Microsoft.AspNetCore.Identity;
using systemudvikling.Models;
using systemudvikling.Repositories;

namespace systemudvikling.Services
{
    public interface IUserService
    {
        Task<User?> ValidateCredentials(string username, string password);
        Task DeleteUserById(int id);

        Task<bool> CreateNewUserAccount(string username, string password);
    }

    public class UserService : IUserService
    {
        private readonly int AdminRoleId = 1;
        private readonly int UserRoleId = 3;

        private readonly IUserRepository _repo;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            UserDto? userDto = await _repo.GetUserByUsername(username.Trim());
            if (userDto is null)
            {
                return null;
            }

            return MapDtoToUser(userDto);
        }

        public async Task<User?> GetUserById(int id)
        {
            UserDto? userDto = await _repo.GetUserById(id);
            if (userDto is null)
            {
                return null;
            }

            return MapDtoToUser(userDto);
        }

        public Task UpdateUser(User user)
        {
            return _repo.UpdateUser(user);
        }

        public Task DeleteUserById(int id)
        {
            return _repo.DeleteUserById(id);
        }

        public async Task<User?> ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            UserDto? userDto = await _repo.GetUserByUsername(username.Trim());
            if (userDto is null || string.IsNullOrWhiteSpace(userDto.PasswordHash))
            {
                return null;
            }

            User user = MapDtoToUser(userDto);
            try
            {
                PasswordVerificationResult result = _hasher.VerifyHashedPassword(user, userDto.PasswordHash, password);
                if (result == PasswordVerificationResult.Failed)
                {
                    return null;
                }
            }
            catch (FormatException)
            {
                return null;
            }

            return user;
        }

        public async Task ChangePassword(int userId, string newPassword)
        {
            User? user = await GetUserById(userId);
            if (user is null)
            {
                throw new InvalidOperationException("User was not found");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(newPassword);
            string passwordHash = _hasher.HashPassword(user, newPassword);
            await _repo.UpdatePassword(userId, passwordHash);
        }

        public async Task<bool> CreateNewUserAccount(string username, string password)
        {
            return await CreateUser(username, password, 3);
        }

        private async Task<bool> CreateUser(string username, string password, int roleId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(username);
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            User user = new User();
            user.Username = username.Trim();
            string passwordHash = _hasher.HashPassword(user, password);
            return await _repo.CreateUser(user.Username, passwordHash, roleId);
        }

        private static User MapDtoToUser(UserDto userDto)
        {
            User user = new User();
            user.Id = userDto.Id;
            user.Username = userDto.Username;
            user.RoleId = userDto.RoleId;
            user.RoleName = userDto.RoleName;
            return user;
        }
    }
}
