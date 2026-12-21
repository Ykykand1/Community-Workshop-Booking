using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.RegisterUserDTO;

using Microsoft.AspNetCore.Identity;

namespace Community_Workshop_Booking.Services;

public class AuthorizationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthorizationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }
    public async Task<IdentityResult> Register(RegisterDto dto )
    {
        //krijojme user me username , email display name
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = dto.DisplayName,
        };

        //rezultati me perdoruesin e krijuar dhe passwordin 
        var result = await _userManager.CreateAsync(
            user, dto.Password);
        
        if (result.Succeeded)
        {
            //nese eshte e sukseshme krijohet useri me rolin e caktuar
            await _userManager.AddToRoleAsync(user, "Attendee");
        }
        return result;
    }
    
}
