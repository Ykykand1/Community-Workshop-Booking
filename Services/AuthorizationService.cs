using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.RegisterUserDTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

using Microsoft.AspNetCore.Identity;

namespace Community_Workshop_Booking.Services;

public class AuthorizationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthorizationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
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

    public async Task<string?> Login(LoginDto dto)
    {
        //gjejme perdoruesi me ane te emailit
        var user = await _userManager.FindByEmailAsync(dto.Email);
        //nese perdoruesi eshte bosh ose passwordi nuk perputhet
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return null;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? " "),
            new(ClaimTypes.Email, user.Email ?? ""),
        };

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        
        var issuer = _configuration["JWT:Issuer"] 
                     ?? throw new InvalidOperationException("Issuer mungon");
        
        var audience = _configuration["JWT:Audience"] 
                     ?? throw new InvalidOperationException("Audience mungon");
        
        var secretKey = _configuration["JWT:Key"] 
                     ?? throw new InvalidOperationException("Key mungon");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var signInCredentials = new SigningCredentials
        (
            key, 
            SecurityAlgorithms.HmacSha256Signature
        );

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: signInCredentials
        );

        return  new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
