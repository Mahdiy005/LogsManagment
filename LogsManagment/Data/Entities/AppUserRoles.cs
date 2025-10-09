using Microsoft.AspNetCore.Identity;

namespace LogsManagment.Data.Entities
{
    public class AppUserRoles : IdentityUserRole<int>
    {
        public virtual IdentityRole<int> Role { get; set; }
    }
}
