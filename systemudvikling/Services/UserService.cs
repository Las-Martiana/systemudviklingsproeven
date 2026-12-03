using systemudvikling.Repositories;

namespace systemudvikling.Services
{
    public interface IUserService
    {
        Task<string?> GetTest();
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<string?> GetTest()
        {
            string? data = await _repo.GetTest();

            return data;
        }
    }
}
