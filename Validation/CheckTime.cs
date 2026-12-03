using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;

namespace Community_Workshop_Booking.Validation;

public class CheckTimeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;
        var date = (DateTime)value;

        return date < DateTime.UtcNow  ? new ValidationResult("Data e regjistrimit nuk mund te jete me e vogel se data aktuale ")
            :  ValidationResult.Success;
        
    }
}