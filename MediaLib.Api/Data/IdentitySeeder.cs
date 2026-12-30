
using Microsoft.AspNetCore.Identity;
using MediaLib.Api.Models;

namespace MediaLib.Api.Data;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(
        IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = serviceProvider
            .GetRequiredService<UserManager<Utilisateur>>();

        string[] roles =
        {
            "Membre",
            "Bibliothecaire",
            "Admin"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }

        // Create test librarian
        await CreateTestUserAsync(
            userManager,
            "bibliothecaire@medialib.com",
            "Biblio@12345",
            "Test",
            "Bibliothecaire",
            "Bibliothecaire");

        // Create test administrator
        await CreateTestUserAsync(
            userManager,
            "admin@medialib.com",
            "Admin@12345",
            "Test",
            "Admin",
            "Admin");
        // Create test member
        await CreateTestUserAsync(
            userManager,
            "membre@medialib.com",
            "Membre@12345",
            "Test",
            "Membre",
            "Membre");
    }

    private static async Task CreateTestUserAsync(
        UserManager<Utilisateur> userManager,
        string email,
        string password,
        string nom,
        string prenom,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new Utilisateur
            {
                UserName = email,
                Email = email,
                Nom = nom,
                Prenom = prenom,
                DateInscription = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                user, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var result = await userManager.AddToRoleAsync(user, role);

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }
        }
    }
}
