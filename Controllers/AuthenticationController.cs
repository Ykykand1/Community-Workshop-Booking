using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.RegisterUserDTO;
using Community_Workshop_Booking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Community_Workshop_Booking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly AuthorizationService _authorizationService;

    public AuthenticationController(AuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterDto>> RegisterUser([FromBody] RegisterDto dto)
    {
        var userCreate = await _authorizationService.Register(dto);
        if (!userCreate.Succeeded)
        {
            return BadRequest(userCreate.Errors);
        }

        return Ok("Perdoruesi u krijua me sukses");
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _authorizationService.Login(dto);
        if (user == null)
        {
            return Unauthorized("Email ose pasword i gabuar");
        }

        return Ok(new
        {
            accessToken = user,
            tokenType = "Bearer",
            expires = 10800
        });
    }
}
