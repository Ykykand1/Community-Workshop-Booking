using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;
using Community_Workshop_Booking.Models;

namespace Community_Workshop_Booking.Validation;

public class CheckCapacityAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;

        var database = validationContext.GetService(typeof(CommunityWorkshopContext)) as CommunityWorkshopContext;

        if (database is null) return ValidationResult.Success;

        var capacity = (int)value;
        if (validationContext.ObjectInstance is not WorkshopModel model) return ValidationResult.Success;
        if (capacity == null) return ValidationResult.Success;
        var venue= database.Venue.FirstOrDefault(v => v.VenueId == model.VenueId );

        if (venue is not null && capacity > venue.MaxCapacity)
        {
            return new ValidationResult("Kapaciteti nuk mund te jete me i madhe se kapaciteti maksimal");
        }
        return ValidationResult.Success;
    }
}