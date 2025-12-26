using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Xml.Linq;

namespace Auth.API.DTO
{
    public class UserRoleInfo
    {
        public int CompanyID { get; set; }

        public int UserID { get; set; }

        public int RoleID { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? AssignedDate { get; set; }

        public int? AssignedBy { get; set; }

        public bool? IsActive { get; set; }
    }
    public partial class UserRole : UserRoleInfo
    {
        [Key]
        public int ID { get; set; }

        public bool? Suspend { get; set; }
    }
}
