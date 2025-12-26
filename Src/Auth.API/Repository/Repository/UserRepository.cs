using Auth.API.DTO;

namespace Auth.API.Repository
{
    public class UserRepository : IUserRepository
    {
        public async Task<User> AddAsync(User user)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int ID, int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<User>> GetAllAsync(int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetByEmailAsync(string email, int companyId = 0)
        {
            var user = Mock.GetUser(email);
            return await Task.FromResult(user);
        }

        public Task<User?> GetByIdAsync(int ID, bool include = true)
        {
            var user = Mock.GetUserById(ID);
            return Task.FromResult(user);
        }
        public Task<User?> GetByIdAsync(int ID, string refreshToken, bool include = true)
        {
            var user = Mock.GetUserById(ID);
            user.RefreshToken = refreshToken;
            return Task.FromResult(user);
        }
        public async Task<User?> GetByRefreshTokenAsync(string refreshToken, int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetByResetKeyAsync(Guid resetKey)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ToggleActiveAsync(int ID, int userId, int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<User> UpdateAsync(User user)
        {
            return await Task.FromResult(user);
        }

        public async Task<bool> UserExists(string emailID, int companyId, int ID = 0)
        {
            throw new NotImplementedException();
        }
    }
}
