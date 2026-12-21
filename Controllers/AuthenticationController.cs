using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.RegisterUserDTO;
using Community_Workshop_Booking.Services;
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

}
