using Auth.API.DTO;

namespace Auth.API.Repository
{
    public interface IUserRoleRepository
    {
        Task<IEnumerable<UserRole>> GetAllAsync(int companyId);
        Task<UserRole?> GetByIdAsync(int ID, int companyId, bool include = true);
        Task<UserRole> AddAsync(UserRole userRole);
        Task<UserRole> UpdateAsync(UserRole userRole);
        Task<bool> DeleteAsync(int ID, int companyId);
        Task<bool> AssignRoles(AssignRolesRequest request, int userId, int companyId);
        Task<UserRoleResponseDto> GetUserRolesByUserId(int userId);
        Task<bool> DeleteUserRolesByUserId(int userId);
        Task<IEnumerable<UserRoleResponseDto>> GetUserRoles(int companyId);
    }
}
