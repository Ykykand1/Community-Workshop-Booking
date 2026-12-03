namespace Community_Workshop_Booking.Models.RegistrationDTO;

public class UpdateRegistration
{
    public int WorkshopId { get; set; }
    
    public string UserId { get; set; }
    
    public RegistrationStatus Status { get; set; }
}