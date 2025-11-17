using System.ComponentModel.DataAnnotations;

namespace EventManager.API.ValidationAttributes
{
    public class NoPastDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                return dateTime >= DateTime.Now;
            }

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"The {name} field must not be a past date. It must be DateTime.Now or later.";
        }
    }
}
