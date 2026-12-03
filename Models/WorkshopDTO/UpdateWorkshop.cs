using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models.WorkshopDTO;

public class UpdateWorkshop
{
    [Required]public string? Title {get; set;}
    
    [Required]public string? Description {get; set;}
    
    [CheckTime]
    [Required]public DateTime StartTime {get; set;}
    
    [EndTimeAfterStartTime]
    [Required]public DateTime EndTime {get; set;}
    
    [CheckCapacity]
    public int Capacity {get; set;}
    
    public decimal Price{get; set;}
    
    public WorkshopStatus Status {get; set;}
}