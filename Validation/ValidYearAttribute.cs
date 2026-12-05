using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Validation
{
    public class ValidYearAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int year)
            {
              
                int currentYear = DateTime.Now.Year;
                int maxYear = currentYear + 1; 
                int minYear = 1000; 

                if (year < minYear || year > maxYear)
                {
                    return new ValidationResult($"Год издания должен быть между {minYear} и {maxYear}");
                }
            }
            return ValidationResult.Success;
        }
    }
}