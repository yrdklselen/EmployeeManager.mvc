using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EmployeeManager.mvc.Models;

namespace EmployeeManager.mvc.Security
{
    public class AppIdentityDbContext : IdentityDbContext<AppIdentityUser, AppIdentityRole,string>
    { 
     public AppIdentityDbContext
     (DbContextOptions<AppIdentityDbContext> options) : base(options)
        { }

    }














    }  
