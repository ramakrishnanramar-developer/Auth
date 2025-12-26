using Auth.API.DTO;

namespace Auth.API.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync(int companyId);
        Task<User?> GetByIdAsync(int ID, bool include = true);
        Task<User?> GetByIdAsync(int ID, string refresh, bool include = true);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(int ID, int userId);
        Task<bool> ToggleActiveAsync(int ID, int userId, int companyId);
        Task<bool> UserExists(string emailID, int companyId, int ID = 0);

        Task<User?> GetByEmailAsync(string email, int companyId = 0);
        Task<User?> GetByRefreshTokenAsync(string refreshToken, int companyId);
        Task<User?> GetByResetKeyAsync(Guid resetKey);
        //Task UpdateAsync(User user);
    }
}
