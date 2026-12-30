using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;


namespace Community_Workshop_Booking.Validation;

public class UniqueNameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is null) return ValidationResult.Success;

        if (validationContext.GetService(typeof(CommunityWorkshopContext)) is not CommunityWorkshopContext database) return ValidationResult.Success;

        var name = value.ToString()?.Trim();
        if (string.IsNullOrEmpty(name)) return ValidationResult.Success;
        var  categoryExists = database.Category.Any(c => c.CategoryName == name);
        return categoryExists 
            ? new ValidationResult("Kjo emer kategorie eshte aktualisht ne perdorim")
            : ValidationResult.Success;
    } 
}