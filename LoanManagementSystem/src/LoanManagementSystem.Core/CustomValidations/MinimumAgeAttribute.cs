using System;
using System.ComponentModel.DataAnnotations;
namespace LoanManagementSystem.Core.CustomValidations;

public class MinimumAgeAttribute : ValidationAttribute
{
    private readonly int _minimumAge;

    public MinimumAgeAttribute(int minimumAge)
    {
        _minimumAge = minimumAge;
        ErrorMessage = $"User must be at least {_minimumAge} years old.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        var dateOfBirth = (DateTime)value;

        if (dateOfBirth > DateTime.UtcNow.Date)
            return new ValidationResult("Date of birth cannot be in the future.");

        var age = DateTime.UtcNow.Year - dateOfBirth.Year;

        if (dateOfBirth > DateTime.UtcNow.AddYears(-age))
            age--;

        return age >= _minimumAge
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
