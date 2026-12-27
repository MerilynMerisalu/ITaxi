using Contracts.EstonianPersonalIdentifierCode;
using EstonianPersonalCode.Core;
using EstonianPersonalCode.DataAnnotations.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace EstonianPersonalCode.DataAnnotations.Providers
{
    public class DefaultPersonalCodeErrorMessageProvider : IPersonalCodeErrorMessageProvider
    {
        public string GetErrorMessage(EstonianPersonalCodeValidationError error)
        {
            var resourceKey = error.ToString();
            var translationResult = ValidationMessages.ResourceManager.GetString(resourceKey);
           return translationResult ?? ValidationMessages.InvalidPersonalCode;
        }
    }
}
