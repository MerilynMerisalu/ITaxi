using EstonianPersonalCode.Core;

namespace Contracts.EstonianPersonalIdentifierCode
{
    public interface IPersonalCodeErrorMessageProvider
    {
        string GetErrorMessage(EstonianPersonalCodeValidationError error);
    }
}
