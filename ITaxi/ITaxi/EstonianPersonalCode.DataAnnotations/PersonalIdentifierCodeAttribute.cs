using Contracts.EstonianPersonalIdentifierCode;
using EstonianPersonalCode.Core;
using EstonianPersonalCode.DataAnnotations.Providers;
using System.ComponentModel.DataAnnotations;


namespace EstonianPersonalCode.DataAnnotations
{
    public class PersonalIdentifierCodeAttribute : ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? personalIdentifierCode = value?.ToString();

            if (string.IsNullOrWhiteSpace(personalIdentifierCode))
            {
                return ValidationResult.Success;
            }
            var result = EstonianPersonalCodeValidator.Validate(personalIdentifierCode);
            if (result.IsValid)
                return ValidationResult.Success;

            var messageProvider = validationContext.GetService(typeof(IPersonalCodeErrorMessageProvider))
                 as IPersonalCodeErrorMessageProvider ?? new DefaultPersonalCodeErrorMessageProvider();
            var error = messageProvider.GetErrorMessage(result.Error);
            return new ValidationResult(
     error,
     validationContext.MemberName is not null
         ? [validationContext.MemberName]
         : []);
        }
    }
}
