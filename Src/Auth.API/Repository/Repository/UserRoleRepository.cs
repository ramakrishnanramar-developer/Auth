using Auth.API.DTO;

namespace Auth.API.Repository
{
    public class UserRoleRepository : IUserRoleRepository
    {
        public async Task<UserRole> AddAsync(UserRole userRole)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AssignRoles(AssignRolesRequest request, int userId, int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int ID, int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteUserRolesByUserId(int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserRole>> GetAllAsync(int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<UserRole?> GetByIdAsync(int ID, int companyId, bool include = true)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserRoleResponseDto>> GetUserRoles(int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<UserRoleResponseDto> GetUserRolesByUserId(int userId)
        {
            var userRoles = Mock.GetUserRoles(userId);
            return await Task.FromResult(userRoles);
        }

        public async Task<UserRole> UpdateAsync(UserRole userRole)
        {
            throw new NotImplementedException();
        }
    }
}
