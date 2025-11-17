using System.ComponentModel.DataAnnotations;
using EventManager.API.Data.Entities;

namespace EventManager.API.ValidationAttributes
{
    public class DescriptionMustNotContainNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is Event eventObject)
            {
                if (value is string description)
                {
                    string name = eventObject.Name ?? string.Empty;

                    if (string.IsNullOrEmpty(name))
                    {
                        return ValidationResult.Success;
                    }

                    if (description.Contains(name, StringComparison.OrdinalIgnoreCase))
                    {
                        return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
                    }
                }
            }

            return ValidationResult.Success;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"The {name} field must not contain the event name.";
        }
    }
}
