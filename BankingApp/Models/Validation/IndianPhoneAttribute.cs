using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class IndianPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("Phone number is required.");

        string phone = value.ToString();
        if (Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
            return ValidationResult.Success;

        return new ValidationResult("Invalid Indian phone number. Must start with 6-9 and be 10 digits.");
    }
}
