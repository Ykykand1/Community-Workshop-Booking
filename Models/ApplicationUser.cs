using Microsoft.AspNetCore.Identity;

namespace Community_Workshop_Booking.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } =  string.Empty;
}