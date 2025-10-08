using Microsoft.AspNetCore.Identity;

namespace LogsManagment.Data.Seeds
{
    public static class RolesSeed
    {
        public static void Seed(RoleManager<IdentityRole<int>> roleManager)
        {
            string[] roleNames = { "Admin", "Regular" };

            foreach (var roleName in roleNames)
            {
                var roleExists = roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult();
                if (!roleExists)
                {
                    roleManager.CreateAsync(new IdentityRole<int>(roleName)).GetAwaiter().GetResult();
                }
            }
        }
    }
}
