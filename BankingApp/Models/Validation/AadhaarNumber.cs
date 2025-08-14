using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class AadhaarNumberAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("Aadhaar number is required.");

        string aadhaar = value.ToString();
        if (Regex.IsMatch(aadhaar, @"^\d{12}$"))
            return ValidationResult.Success;

        return new ValidationResult("Invalid Aadhaar number. Must be exactly 12 digits.");
    }
}
