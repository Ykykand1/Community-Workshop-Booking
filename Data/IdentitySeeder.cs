using System.Net.Mime;
using Community_Workshop_Booking.Models;
using Microsoft.AspNetCore.Identity;

namespace Community_Workshop_Booking.Data;

//krijimi i tre tabelave (entiteteve) admin , organizuesi dhe atenduesit
public static  class IdentitySeeder
{
    //IServiceProvider ->
    public static async Task SeedRoles(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roles =
        [
            "Admin",
            "Organizer",
            "Attendee"
         
        ];

        //ky bllok kodi sherben qe mos te krijoj dy here rolet ne start te app
        foreach (var role in roles)
        {
            //kontrollojme nqs ekziston roli ne databaze
            if (!await roleManager.RoleExistsAsync(role))
            {
                //nqs jo krijojme rolin
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public static async Task SeedAdmin(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            
        const string adminDisplayName = "Admin";
        const string adminEmail = "admin123@gmail.com";
        const string  adminPassword = "Admin12345!";
        
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = adminDisplayName,
                EmailConfirmed = true,
            };

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", createResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }
    
}
