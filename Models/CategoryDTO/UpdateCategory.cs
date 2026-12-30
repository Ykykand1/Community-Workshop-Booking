using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models.CategoryDTO;

public class UpdateCategory
{
    [UniqueName]
    public required string CategoryName { get; set; }
}