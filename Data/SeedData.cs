using Microsoft.AspNetCore.Identity;

namespace HelpdeskTicketing.Data;

public static class SeedData
{
    public static async Task InitialiseAsync (IServiceProvider services) 
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "User", "Technician", "Admin" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await CreateUser(userManager, "admin@helpdesk.com", "Something@2246", "Admin");
        await CreateUser(userManager, "tech@helpdesk.com", "Something@2246", "Technician");
    }

    private static async Task CreateUser(UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await userManager.CreateAsync(user, password);
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }
}