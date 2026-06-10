using Microsoft.AspNetCore.Identity;

namespace EmployeeManager.mvc.Security
{
    public class AppIdentityRole: IdentityRole
    {

        public string Description { get; set; }
    }
}
