using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models.CategoryDTO;

public class UpdateCategory
{
    [UniqueName]
    public string CategoryName { get; set; }
}