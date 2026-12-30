namespace Community_Workshop_Booking.Models;
using System.ComponentModel.DataAnnotations;

public enum RegistrationStatus
{
    Active,
    Inactive
}

public class RegistrationModel
{
    [Key]
    public int RegistrationId { get; set; }
    
    public WorkshopModel? Workshop { get; set; }
  
    public int WorkshopId { get; set; }
    
    
    public required ApplicationUser User { get; set; }
    
    public required string UserId { get; set; }
    
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public RegistrationStatus Status { get; set; } = RegistrationStatus.Active;
    
    public bool IsDeleted  { get; set; } =  false;
}