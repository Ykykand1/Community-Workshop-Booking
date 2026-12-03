using System.ComponentModel.DataAnnotations;

namespace Community_Workshop_Booking.Models.RegistrationDTO;

public class CreateRegistration
{
    [Required]
    public int WorkshopId { get; set; }
    
    [Required]
    public string UserId { get; set; }

    public RegistrationStatus Status { get; set; }
}