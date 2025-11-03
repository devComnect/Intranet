/*

using Microsoft.AspNetCore.Identity;

using System;
using System.Threading.Tasks;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider, string adminPassword)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Crie o role de administrador, se necessário
        var roleName = "Admin";
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        // Crie o usuário administrador, se necessário
        var userName = "admin@example.com";
        var user = await userManager.FindByNameAsync(userName);
        if (user == null)
        {
            user = new IdentityUser(userName);
            await userManager.CreateAsync(user, adminPassword);
        }

        // Adicione o usuário administrador ao role de administrador, se necessário
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            await userManager.AddToRoleAsync(user, roleName);
        }
    }
}

*/
