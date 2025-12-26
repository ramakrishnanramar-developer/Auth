using FluentValidation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auth.API.DTO
{
    public class UserRoleBaseDTO : UserRoleInfo
    {
    }
    public class UserRoleDTO : UserRoleBaseDTO
    {
        public string CompanyName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
    }
    public class AssignRolesRequest
    {
        public int UserId { get; set; }
        public List<int> RoleId { get; set; } = new();
    }
    public class UserRoleResponseDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<DropdownData> Roles { get; set; } = new();
        public bool Active { get; set; }
    }
    public class UserRoleDTOWithId : UserRoleDTO
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
    }
    public class DropdownData
    {

        public int ID { get; set; }

        public string Name { get; set; } = "";
    }
    public class DropdownDataWithParentId : DropdownData
    {
        public int? ParentId { get; set; }
    }
    public class UserRoleDTOValidator : AbstractValidator<UserRoleDTO>
    {
        public UserRoleDTOValidator()
        {
            RuleFor(x => x.CompanyID)
                .GreaterThan(0).WithMessage("CompanyId must be greater than 0.");

            RuleFor(x => x.UserID)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.RoleID)
                .GreaterThan(0).WithMessage("RoleId must be greater than 0.");
        }
    }
}
