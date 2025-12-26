using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Auth.API.DTO
{
    public class UserInfo
    {
        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? EmployeeCode { get; set; }

        public string PasswordHash { get; set; } = null!;

        public string PasswordSalt { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? LastLogin { get; set; }

        public bool? IsActive { get; set; }

        public string Name { get; set; } = null!;

        public string? ImagePath { get; set; }
    }
    public partial class User : UserInfo
    {
        [Key]
        public int ID { get; set; }
        public int CompanyID { get; set; }


        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDate { get; set; }

        public bool? Suspend { get; set; }

        public bool? ForcePasswordReset { get; set; }

        public Guid? ResetKey { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ResetKeyExpiry { get; set; }

        [StringLength(1000)]
        public string? RefreshToken { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? RefreshTokenExpiryTime { get; set; }


    }
}
