using App.Enum.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalIdentifierCode
{
    public static class BirthDateValidator
    {
        public static bool ValidateAge(DateTime dateOfBirth, int minimumAge)
        {
            return dateOfBirth.Date <= DateTime.Today.AddYears(-minimumAge);

        }
        public static bool ValidateDateOfBirth(DateTime dateOfBirth, bool isTodayAllowed = false)
        {
            if(isTodayAllowed)
            {
                return dateOfBirth.Date <= DateTime.Today;
            }
            
            return dateOfBirth.Date < DateTime.Today;
                

        }
    }
}
