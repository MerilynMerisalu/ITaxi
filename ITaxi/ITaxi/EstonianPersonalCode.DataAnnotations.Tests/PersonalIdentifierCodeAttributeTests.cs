using Contracts.EstonianPersonalIdentifierCode;
using EstonianPersonalCode.Core;
using EstonianPersonalCode.DataAnnotations.Providers;
using Moq;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace EstonianPersonalCode.DataAnnotations.Tests
{
    public class PersonalIdentifierCodeAttributeTests : IDisposable
    {
        private readonly PersonalIdentifierCodeAttribute _personalIdentifierCodeAttribute;
        private readonly ValidationContext _validationContext;
        private readonly CultureInfo _originalUICulture;

        public PersonalIdentifierCodeAttributeTests()
        {
            _originalUICulture = CultureInfo.CurrentUICulture;

            _personalIdentifierCodeAttribute = new PersonalIdentifierCodeAttribute();

            _validationContext = new ValidationContext(new object())
            {
                MemberName = "PersonalIdentifier"
            };
        }

        public void Dispose()
        {
            CultureInfo.CurrentUICulture = _originalUICulture;
        }

    

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void IsValid_NullOrWhiteSpace_ReturnsSuccess(string? personalIdentifierCode)
        {
           
            // Act

            var result = _personalIdentifierCodeAttribute.GetValidationResult(value: personalIdentifierCode, 
                validationContext:_validationContext);

            // Assert

            Assert.Equal(ValidationResult.Success, result);

        }

        [Theory]
        [InlineData("49308140878")]
        public void IsValid_PersonalIdentifierCodeIsCorrect_ReturnsSuccess(string? personalIdentifierCode)
        {
           

            // Act
            var result = _personalIdentifierCodeAttribute
                .GetValidationResult(value: personalIdentifierCode, validationContext:_validationContext);

            // Assert

            Assert.Equal(ValidationResult.Success, result);


        }

        [Theory]
        [InlineData("123", "et-EE",
            "Isikukood peab koosnema täpselt 11 numbrist.")]
        [InlineData("123", "en-US",
     "The personal identification code must be exactly 11 digits long.")]
        public void IsValid_InvalidLength_ReturnsLocalizedErrorMessage(
     string personalIdentifierCode,
     string culture,
     string expectedErrorMessage)
        {
            // Arrange
            CultureInfo.CurrentUICulture = new CultureInfo(culture);

            // Act
            var result = _personalIdentifierCodeAttribute
                .GetValidationResult(personalIdentifierCode, _validationContext);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedErrorMessage, result.ErrorMessage);
            Assert.Contains("PersonalIdentifier", result.MemberNames);
        }

        [Fact]
        public void IsValid_MissingMemberName_ReturnsEmptyMemberNames()
        {
            // Arrange
            _validationContext.MemberName = null;

            // Act
            var result = _personalIdentifierCodeAttribute
                .GetValidationResult("123", _validationContext);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.MemberNames);
        }
        [Fact]
        public void IsValid_CustomMessageProvider_UsesCustomProvider()
        {
            // Arrange
            var mockProvider = new Mock<IPersonalCodeErrorMessageProvider>();

            mockProvider
                .Setup(x => x.GetErrorMessage(
                    EstonianPersonalCodeValidationError.InvalidLength))
                .Returns("Custom error message");

            _validationContext.InitializeServiceProvider(type =>
                type == typeof(IPersonalCodeErrorMessageProvider)
                    ? mockProvider.Object
                    : null);

            // Act
            var result = _personalIdentifierCodeAttribute
                .GetValidationResult("123", _validationContext);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Custom error message", result.ErrorMessage);

            mockProvider.Verify(
                x => x.GetErrorMessage(
                    EstonianPersonalCodeValidationError.InvalidLength),
                Times.Once);
        }

    }
}
