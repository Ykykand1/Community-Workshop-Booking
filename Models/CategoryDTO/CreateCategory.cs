using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models.CategoryDTO;

public class CreateCategory
{
    [Required , UniqueName]
    public string CategoryName { get; set; }
}