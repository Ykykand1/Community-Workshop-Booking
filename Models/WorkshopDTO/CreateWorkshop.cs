using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models.WorkshopDTO;

public class CreateWorkshop
{
    [Required] public string Title {get; set;}
    
    [Required] public string Description {get; set;}
    
    [CheckTime]
    [Required]public DateTime StartTime {get; set;}
    
    [EndTimeAfterStartTime]
    [Required]public DateTime EndTime {get; set;}
    
    [CheckCapacity]
    public int Capacity {get; set;}
    
    [Required] public decimal Price{get; set;}
    
    public WorkshopStatus Status {get; set;}
    
    public int CategoryId {get; set;}
    
    public int VenueId {get; set;}
    
    public string OrganizerId {get; set;}
}