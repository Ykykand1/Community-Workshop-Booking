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
}