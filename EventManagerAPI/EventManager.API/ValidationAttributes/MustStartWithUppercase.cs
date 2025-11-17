using System.ComponentModel.DataAnnotations;

namespace EventManager.API.ValidationAttributes
{
    public class MustStartWithUppercaseAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is string str)
            {
                if (string.IsNullOrEmpty(str))
                {
                    return false;
                }

                return char.IsUpper(str[0]);
            }

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"The {name} field must start with an uppercase letter.";
        }
    }
}
