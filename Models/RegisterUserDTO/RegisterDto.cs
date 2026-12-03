using System.ComponentModel.DataAnnotations;

namespace Community_Workshop_Booking.Models.RegisterUserDTO;

public class RegisterDto
{
    public string DisplayName { get; set; }
    
    [Required]
    public string Email { get; set; }
    
    [Required]
    public string Password { get; set; }
}