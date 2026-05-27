using Microsoft.AspNetCore.Identity;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? DepartmentName { get; set; }
        // Additional properties can be added here
    }
}
