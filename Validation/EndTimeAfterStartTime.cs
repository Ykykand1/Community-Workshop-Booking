using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;
using Community_Workshop_Booking.Models;

namespace Community_Workshop_Booking.Validation;

public class EndTimeAfterStartTimeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;

        var workshop = validationContext.ObjectInstance as WorkshopModel;
        
        var endTime = (DateTime) value;
        if (endTime <= workshop.StartTime)
        {
            return new ValidationResult("EndTime nuk mund te jete pas ores se fillimit");
        }
        return ValidationResult.Success;
    }
}