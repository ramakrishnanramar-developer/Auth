using Auth.API.DTO;

namespace Auth.API
{
    public class Mock
    {
        public static UserRoleResponseDto GetUserRoles(int id)
        {
            return new UserRoleResponseDto
            {
                UserId = id,
                Name = "Ramakrishnan Ramar",
                Active = true,
                Roles = new List<DropdownData>
                {
                    new DropdownData { ID = 1, Name = "Admin" },
                    new DropdownData { ID = 2, Name = "FinanceManager" },
                    new DropdownData { ID = 3, Name = "HR" },
                   // new DropdownData { ID = 4, Name = "Super Admin" }
                }
            };
        }
        public static User GetUser(string email)
        {
            return new User
            {
                ID = 1,
                CompanyID = 1,
                Email = email,
                Phone = "+91-9000000000",
                EmployeeCode = "EMP001",
                PasswordHash = "MRrF+nj9UDor8GpN5epIUq1srbmVKBgAxlcYpEelCvM=",
                PasswordSalt = "5n48rF7nV79XHZj+Fyafsg==",
                LastLogin = null,
                IsActive = true,
                CreatedDate = DateTime.Parse("2025-08-27 19:16:34.040"),
                CreatedBy = null,
                UpdatedBy = null,
                UpdatedDate = DateTime.Parse("2025-09-02 10:05:58.000"),
                Suspend = false,
                Name = "Ramakrishnan Ramar",
                ImagePath = null,
                ForcePasswordReset = false,
                ResetKey = null,
                ResetKeyExpiry = DateTime.Parse("2025-09-02 11:05:32.223"),
                RefreshToken = "zzDT47z03o9bg/aNC8ETI2XUW2ZXiT95hBzpBQHcsFhSUbtuyMLuXI89cSgA2X3PyNktJCI7qa8Jo9wuoNTxlA=="
            };
        }
        public static User GetUserById(int id)
        {
            return new User
            {
                ID = id,
                CompanyID = 1,
                Email = "email@gmail.com",
                Phone = "+91-9000000000",
                EmployeeCode = "EMP001",
                PasswordHash = "MRrF+nj9UDor8GpN5epIUq1srbmVKBgAxlcYpEelCvM=",
                PasswordSalt = "5n48rF7nV79XHZj+Fyafsg==",
                LastLogin = null,
                IsActive = true,
                CreatedDate = DateTime.Parse("2025-08-27 19:16:34.040"),
                CreatedBy = null,
                UpdatedBy = null,
                UpdatedDate = DateTime.Parse("2025-09-02 10:05:58.000"),
                Suspend = false,
                Name = "Ramakrishnan Ramar",
                ImagePath = null,
                ForcePasswordReset = false,
                ResetKey = null,
                ResetKeyExpiry = DateTime.Parse("2025-09-02 11:05:32.223"),
                RefreshToken = "zzDT47z03o9bg/aNC8ETI2XUW2ZXiT95hBzpBQHcsFhSUbtuyMLuXI89cSgA2X3PyNktJCI7qa8Jo9wuoNTxlA=="
            };
        }
    }
}
