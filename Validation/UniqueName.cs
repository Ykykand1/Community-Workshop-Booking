using System.ComponentModel.DataAnnotations;
using Community_Workshop_Booking.Data;


namespace Community_Workshop_Booking.Validation;

public class UniqueNameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is null) return ValidationResult.Success;
        
        var database = validationContext.GetService(typeof(CommunityWorkshopContext)) as CommunityWorkshopContext;

        if (database is null) return ValidationResult.Success;

        var name = value.ToString();
        if (!string.IsNullOrEmpty(name))
        {
            bool categoryExists = database.Category.Any(c => c.CategoryName == name);
            if (categoryExists)
            {
                return new ValidationResult("Kjo emer kategorie eshte aktualisht ne perdorim");
            }
        }
        return  ValidationResult.Success;
    } 
}