using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Community_Workshop_Booking.Models;
using System.ComponentModel.DataAnnotations;

public enum WorkshopStatus
{
    Draft = 0,
    Published = 1,
    Completed = 2,
    Cancelled = 3   
}

public class WorkshopModel
{
    [Key]
    public int WorkshopId { get; set; }
    
    [StringLength(70)]
    public string? Title { get; set; }
    
    [StringLength(100)]
    public string? Description { get; set; }
    
    public DateTime StartTime { get; set; }
        
    public DateTime EndTime { get; set; }

    public int Capacity { get; set; }
    
    [Required]
    [Precision(10 , 2)]
    public decimal Price { get; set; }
    
    public WorkshopStatus Status {get; set;} =  WorkshopStatus.Draft;

    public CategoryModel Category { get; set; } = null!;
    
    public int CategoryId { get; set; }
    
    public required VenueModel Venue { get; set; }
    
    public int VenueId{get; set;}

    public ApplicationUser Organizer { get; set; } = null!;

    [ForeignKey("Organizer")] public string OrganizerId { get; set; } = null!;

    public List<RegistrationModel> Registrations { get; set; } = new();

    [NotMapped]
    public int SeatsLeft => Math.Max(
        0,
        Capacity - Registrations.Count(registration =>
            //marri vetem regjistrimet qe jane aktive dhe qe nuk jane te fshira
            registration.Status == RegistrationStatus.Active && !registration.IsDeleted));
    
    [NotMapped]
    public string Badge => SeatsLeft <= 0 ? "Full" : $"{SeatsLeft} seats left";  
        
    public bool IsDeleted  { get; set; } =  false;
}
