using App.Enum.Enum;
using EstonianPersonalCode.Core;
using PersonalIdentifierCode;
using System;
using Xunit;

namespace Tests
{
    public class PersonalIdentifierCodeTests
    {
        public static TheoryData<DateOnly, DateOnly, EncodedSex, Gender> ValidData => new()
        {
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Female, Gender.Female },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Male, Gender.Male },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Female, Gender.Custom },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Male, Gender.Custom }
        };

        public static TheoryData<DateOnly, DateOnly, EncodedSex, Gender> GenderMismatch => new()
        {
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Male, Gender.Female },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 14), EncodedSex.Female, Gender.Male }
        };

        public static TheoryData<DateOnly, DateOnly, EncodedSex, Gender> DateOfBirthMismatch => new()
        {
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 16), EncodedSex.Female, Gender.Female },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 16), EncodedSex.Male, Gender.Male },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 16), EncodedSex.Female, Gender.Custom },
            { new DateOnly(1993, 8, 14), new DateOnly(1993, 8, 16), EncodedSex.Male, Gender.Custom }
        };

        [Theory]
        [MemberData(nameof(ValidData))]
        public void Validate_WhenAllValidationsPass_ReturnsValidResult(
            DateOnly personalIdentifierDateOfBirth,
            DateOnly selectedDateOfBirth,
            EncodedSex personalIdentifierCodeGender,
            Gender selectedGender)
        {
            // Act
            var result = PersonalIdentifierCodeValidator.Validate(
                personalIdentifierDateOfBirth,
                selectedDateOfBirth,
                personalIdentifierCodeGender,
                selectedGender);

            // Assert
            Assert.True(result.IsValid);
            Assert.Equal(PersonalIdentifierCodeValidatorError.None, result.Error);
        }

        [Theory]
        [MemberData(nameof(DateOfBirthMismatch))]
        public void Validate_WhenDateOfBirthDoesNotMatch_ReturnsDateOfBirthMismatchError(
            DateOnly personalIdentifierDateOfBirth,
            DateOnly selectedDateOfBirth,
            EncodedSex personalIdentifierCodeGender,
            Gender selectedGender)
        {
            // Act
            var result = PersonalIdentifierCodeValidator.Validate(
                personalIdentifierDateOfBirth,
                selectedDateOfBirth,
                personalIdentifierCodeGender,
                selectedGender);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal(
                PersonalIdentifierCodeValidatorError.SelectedDateOfBirthDoesNotMatch,
                result.Error);
        }

        [Theory]
        [MemberData(nameof(GenderMismatch))]
        public void Validate_WhenGenderDoesNotMatch_ReturnsGenderMismatchError(
            DateOnly personalIdentifierDateOfBirth,
            DateOnly selectedDateOfBirth,
            EncodedSex personalIdentifierCodeGender,
            Gender selectedGender)
        {
            // Act
            var result = PersonalIdentifierCodeValidator.Validate(
                personalIdentifierDateOfBirth,
                selectedDateOfBirth,
                personalIdentifierCodeGender,
                selectedGender);

            // Assert
            Assert.False(result.IsValid);
            Assert.Equal(
                PersonalIdentifierCodeValidatorError.SelectedGenderDoesNotMatch,
                result.Error);
        }
    }
}