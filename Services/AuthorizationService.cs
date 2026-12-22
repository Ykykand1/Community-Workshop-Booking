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

        //ruajtja e informacionit te userit ne token
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? " "),
            new(ClaimTypes.Email, user.Email ?? ""),
        };

        var roles = await _userManager.GetRolesAsync(user);
        //kalojme ne cdo rrjesht dhe krijojme nje claim per cdo rol
        //perdoret per te verifikuar rolin e perdoruesin ne Controller
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        
        //Konfigurimet E JWT
        //marrim kush e ka krijuar tokenin
        var issuer = _configuration["JWT:Issuer"] 
                     ?? throw new InvalidOperationException("Issuer mungon");
        //per ke eshte krijuar tokeni
        var audience = _configuration["JWT:Audience"] 
                     ?? throw new InvalidOperationException("Audience mungon");
        //celesi sekret i cili perdoret per nenshkrimin e tokenit
        var secretKey = _configuration["JWT:Key"] 
                     ?? throw new InvalidOperationException("Key mungon");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        //percakotojme se si do nenshkruhet token
        var signInCredentials = new SigningCredentials
        (
            // 1) celesi
            key, 
            //2) algoritmi qe ndihmon per nenshkrimin
            SecurityAlgorithms.HmacSha256Signature
        );

        //krijimi i tokenit me parametrat e dhene
        var jwt = new JwtSecurityToken(
            //indentifikon krijuesin e tokenit
            issuer: issuer,
            //identidikon marresin qe do i jepet
            audience: audience,
            //permban info e userit
            claims: claims,
            //sa kohe do te zgjasi tokeni
            expires: DateTime.UtcNow.AddHours(3),
            //percakton se si do nenshkruhet tokeni
            signingCredentials: signInCredentials
        );

        //kthejme tokenin nga objekt ne stringe
        return  new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
