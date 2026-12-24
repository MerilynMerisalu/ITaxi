using App.BLL.Services;
using App.Contracts.BLL;
using App.Enum.Enum;
using EstonianPersonalCode.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalIdentifierCode
{
    public class PersonalIdentifierCodeValidator
    {
        private readonly IAppBLL _appBLL;

        public PersonalIdentifierCodeValidator(IAppBLL appBLL)
        {
            _appBLL = appBLL;
        }

        public PersonalIdentifierCodeValidatorResult Validate(DateOnly personalIdentifierDateOfBirth, DateOnly selectedDateOfBirth, EncodedSex personalIdentifierCodeGender,
            Gender selectedGender)
        {
            var result = ValidateChosenDateOfBirth(personalIdentifierDateOfBirth: personalIdentifierDateOfBirth, selectedDateOfBirth: selectedDateOfBirth);
            if (!result)
            {
                var validatorResult = new PersonalIdentifierCodeValidatorResult
                {
                    IsValid = false,
                    Error = PersonalIdentifierCodeValidatorError.SelectedDateOfBirthDoesNotMatch
                };
                return validatorResult;
            }
            result = ValidateChosenGender(personalIdentifierCodeGender: personalIdentifierCodeGender, selectedGender: selectedGender);
            if (!result)
            {
                var validatorResult = new PersonalIdentifierCodeValidatorResult
                {
                    IsValid = false,
                    Error = PersonalIdentifierCodeValidatorError.SelectedGenderDoesNotMatch
                };
                return validatorResult;
            }

            return new PersonalIdentifierCodeValidatorResult { IsValid = true, Error = PersonalIdentifierCodeValidatorError.None };

        }

        private static bool ValidateChosenGender(EncodedSex personalIdentifierCodeGender, Gender selectedGender)
        {
            if (personalIdentifierCodeGender == EncodedSex.Male && selectedGender == Gender.Male)
                return true;
            else if (personalIdentifierCodeGender == EncodedSex.Female && selectedGender == Gender.Female)
                return true;
            else if(selectedGender == Gender.Custom)
                return true;
            else return false;

        }

        private static bool ValidateChosenDateOfBirth(DateOnly personalIdentifierDateOfBirth, DateOnly selectedDateOfBirth)
        {
            return personalIdentifierDateOfBirth == selectedDateOfBirth;
        }
    }
}
