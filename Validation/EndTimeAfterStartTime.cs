using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;
using Community_Workshop_Booking.Models;

namespace Community_Workshop_Booking.Validation;

public class EndTimeAfterStartTimeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime endTime) return ValidationResult.Success;

        var start = validationContext.ObjectType.GetProperty("StartTime");

        if (start?.GetValue(validationContext.ObjectInstance) is not DateTime startTime)
        {
            return new ValidationResult("Start time nuk u gjend");
        }
        
        return endTime <= startTime ? 
            new ValidationResult("Koha e mbarimit duhet te jete pas kohes se fillimit") 
            : ValidationResult.Success;
    }
}