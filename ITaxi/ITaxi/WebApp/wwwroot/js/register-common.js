
async function CountryIdChanged(value) {
    PopulateDropDownList("countyId", [], false);
    PopulateDropDownList("municipalityId", [], false);
    if (!value) return;
    const response = await fetch(`?handler=SetDropDownCountiesList&countryId=${value}`);
    if (!response.ok) {
        console.error("Fetching counties failed!");
        return;
    }

    const data = await response.json();
    PopulateDropDownList("countyId", data, false);
}
async function CountyIdChanged(value) {
    PopulateDropDownList("municipalityId", [], false);
    const citySelect = document.getElementById('municipalityId')
    if (!value) return;
    const response = await fetch(`?handler=SetDropDownMunicipalitiesList&countyId=${value}`);
    if (!response.ok) {
        console.error("Fetching cities failed!");
        return;
    }

    const data = await response.json();
    PopulateDropDownList("municipalityId", data, false);
}

function GenderValidation(select) {
    const VALUE = Number.parseInt(select.value);
    const selectGenderErrorMessage = select.dataset.chooseGenderErrorMessage;
    const GENDERERRORSPAN = document.getElementById('gender-error-display');
    const PERSONALIDENTIFIERCODEERRORSPAN = document.getElementById('personal-identifier-error');
    if (Number.isNaN(VALUE) === true) {
        GENDERERRORSPAN.textContent = selectGenderErrorMessage;
        return false;

    }

    else {
        GENDERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERCODEERRORSPAN.textContent = "";
        return true;
    }

}
function BirthDateValidation(input) {
    const VALUE = input.value;
    const DATEOFBIRTHERRORSPAN = document.getElementById('error-display');
    const INVALIDDATEOFBIRTHERRORMESSAGE = input.dataset.invalidDateofbirthErrormessage;
    const DATEOFBIRTHISGREATERTHANTODAYERRORMESSAGE = input.dataset.dateofbirthlaterthantodayErrormessage;
    const AGEERRORMESSAGE = input.dataset.ageErrorMessage.replace("{0}", 18);
    let dateOfBirth = new Date(VALUE);
    let result = IsDateOfBirthValid(dateOfBirth);
    if (!result) {
        return DATEOFBIRTHERRORSPAN.textContent = INVALIDDATEOFBIRTHERRORMESSAGE;

    }
    else {
        DATEOFBIRTHERRORSPAN.textContent = '';
    }
    result = IsDateOfBirthGreaterThanAllowed(dateOfBirth, false);
    if (!result) {
        DATEOFBIRTHERRORSPAN.textContent = '';
        return DATEOFBIRTHERRORSPAN.textContent = DATEOFBIRTHISGREATERTHANTODAYERRORMESSAGE;
    }
    else {
        DATEOFBIRTHERRORSPAN.textContent = '';
    }

    result = ComputeAge(dateOfBirth);
    if (!result) {
        DATEOFBIRTHERRORSPAN.textContent = '';
        return DATEOFBIRTHERRORSPAN.textContent = AGEERRORMESSAGE;
    }
    else {
        DATEOFBIRTHERRORSPAN.textContent = '';
    }
}


function ValidatePersonalIdentifierNumber(input) {
    const PERSONALIDENTIFIERNUMBERERRORSPAN = document.getElementById('personal-identifier-error');
    const GENDERSELECT = document.getElementById('gender-select');
    const GENDERERRORSPAN = document.getElementById('gender-error-display');
    const FIELD_NAME = input.labels[0].textContent.trim();
    const VALUE = input.value;
    const REQUIRED_ERROR_MESSAGE = input.dataset.errorMessage.replace("{0}", FIELD_NAME);
    const STRING_LENGTH_ERROR_MESSAGE = input.dataset.lengthErrorMessage;
    const GENDER_MISMATCH_ERROR_MESSAGE = input.dataset.genderMismatchErrorMessage;
    const STRING_LENGTH_MIN = input.minLength;
    const STRING_LENGTH_MAX = input.maxLength;
    const CONTAINS_ONLY_DIGITS_ERROR_MESSAGE = input.dataset.onlyDigitsErrorMessage;
    const CHOOSE_GENDER_ERROR_MESSAGE = input.dataset.chooseGenderErrorMessage;
    const CHOOSE_GENDER_FIRST_ERROR_MESSAGE = input.dataset.chooseGenderFirstErrorMessage;
    const ENTER_DOB_ERROR = input.dataset.enterDobFirstErrorMessage;
    const INVALID_DOB_ERROR_MESSAGE = input.dataset.invalidDobPersonalIdentificationErrorMessage
    const SELECTED_DOB_MISMATCH_PERSONAL_IDENTIFIER_CODE_ERROR_MESSAGE = input.dataset.selectedDateMismatchPersonalIdentifierCodeErrorMessage;
    const CONTROL_DIGIT_ERROR_MESSAGE = input.dataset.invalidPersonalIdenticationCodeErrorMessage;
    const FIRST_DIGIT_INVALID_ERROR_MESSAGE = input.dataset.firstDigitErrorMessage;

    let result = IsNotEmpty(VALUE);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        return PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = REQUIRED_ERROR_MESSAGE;
    }
    result = ValidatePersonalIdentifierLength(VALUE);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent =
            STRING_LENGTH_ERROR_MESSAGE.replace("{0}", FIELD_NAME)
                .replace("{1}", STRING_LENGTH_MIN)
                .replace("{2}", STRING_LENGTH_MAX);
        return PERSONALIDENTIFIERNUMBERERRORSPAN;

    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }

    result = ContainsOnlyDigits(VALUE);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = CONTAINS_ONLY_DIGITS_ERROR_MESSAGE.replace("{0}", FIELD_NAME);
        return PERSONALIDENTIFIERNUMBERERRORSPAN;
    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }

    const GETPERSONALIDENTIFIERFIRSTDIGIT = personalIdentifierCode => Number.parseInt(personalIdentifierCode[0]);
    const PERSONALIDENTIFIERFIRSTDIGIT = GETPERSONALIDENTIFIERFIRSTDIGIT(VALUE);
    const ISFIRSTDIGITVALID = IsFirstDigitValid(PERSONALIDENTIFIERFIRSTDIGIT);
    if (ISFIRSTDIGITVALID !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = FIRST_DIGIT_INVALID_ERROR_MESSAGE;
        return PERSONALIDENTIFIERNUMBERERRORSPAN;
    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }

    const SELECT = document.getElementById('gender-select');

    result = GenderValidation(SELECT);
    if (!result) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = CHOOSE_GENDER_FIRST_ERROR_MESSAGE;
        GENDERERRORSPAN.textContent = CHOOSE_GENDER_ERROR_MESSAGE;
        return;
    }
    const GENDER = document.getElementById('gender-select').value;

    result = ValidateGenderBasedOnPersonalIdentifier(GENDER, PERSONALIDENTIFIERFIRSTDIGIT);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        return PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = GENDER_MISMATCH_ERROR_MESSAGE;
    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }


    const DATE_OF_BIRTH_VALUE = document.getElementById("date_value").value;
    if (IsNotEmpty(DATE_OF_BIRTH_VALUE) !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = ENTER_DOB_ERROR;
        return PERSONALIDENTIFIERNUMBERERRORSPAN;
    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }


    const BIRTHYEARBASE = GetBirthYearBase(PERSONALIDENTIFIERFIRSTDIGIT);
    const PERSONALIDETIFICATIONDATEOFBIRTH = GetDateOfBirthFromPersonalIdentifierNumber(BIRTHYEARBASE, VALUE);
    result = IsDateOfBirthFromPersonalIdentifierNumberValid(PERSONALIDETIFICATIONDATEOFBIRTH);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        return PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = INVALID_DOB_ERROR_MESSAGE;
    }

    result = CompareDateOfBirths(PERSONALIDETIFICATIONDATEOFBIRTH, DATE_OF_BIRTH_VALUE);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
        return PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = SELECTED_DOB_MISMATCH_PERSONAL_IDENTIFIER_CODE_ERROR_MESSAGE;
    }
    else {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = "";
    }


    let computed_control_number = ComputeControlDigit(VALUE);
    result = ValidateControlDigit(VALUE, computed_control_number);
    if (result !== true) {
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = CONTROL_DIGIT_ERROR_MESSAGE;
    }
    else
        PERSONALIDENTIFIERNUMBERERRORSPAN.textContent = '';
}


function ValidateGenderBasedOnPersonalIdentifier(GENDER, PERSONALIDENTIFIERFIRSTDIGIT) {
    GENDER = Number.parseInt(GENDER);
    if (GENDER === 2) {
        if (PERSONALIDENTIFIERFIRSTDIGIT % 2 !== 0)
            return false;
        else
            return true

    }
    else if (GENDER === 3) {
        if (PERSONALIDENTIFIERFIRSTDIGIT % 2 !== 1)
            return false;
        else
            return true;

    }
    else if (GENDER === 1) {
        return true;
    }
    else
        return false;
}
function IsFirstDigitValid(personalIdentifierFirstDigit) {
    const MINIMUM_FIRST_DIGIT_VALUE = 1;
    const MAXIMUM_FIRST_DIGIT_VALUE = 8;

    return personalIdentifierFirstDigit <= MAXIMUM_FIRST_DIGIT_VALUE &&
        personalIdentifierFirstDigit >= MINIMUM_FIRST_DIGIT_VALUE;
}
function GetBirthYearBase(personalIdentifierFirstDigit) {
    switch (personalIdentifierFirstDigit) {
        case 1:
        case 2:
            return 1800;
        case 3:
        case 4:
            return 1900;
        case 5:
        case 6:
            return 2000;
        case 7:
        case 8:
            return 2100;
        default:
            return null;
    }
}

function ValidatePersonalIdentifierLength(personalIdentifier) {
    if (personalIdentifier.length !== 11)
        return false;
    return true;
}





function IsNotEmpty(value) {
    if (!value || value === "") {
        return false;
    }
    return true;
}

function ContainsOnlyDigits(value) {
    return /^\d+$/.test(value);
}



function GetDateOfBirthFromPersonalIdentifierNumber(BASE_OF_DATE_OF_BIRTH, DATE_OF_BIRTH) {
    const DATE_OF_BIRTH_TEXT = DATE_OF_BIRTH.toString();
    const BASE_OF_YEAR_PREFIX = BASE_OF_DATE_OF_BIRTH.toString().substring(0, 2);
    const DATE_OF_BIRTH_YEAR_DIGITS = DATE_OF_BIRTH_TEXT.substring(1, 3);
    const YEAR = BASE_OF_YEAR_PREFIX + DATE_OF_BIRTH_YEAR_DIGITS;
    const DATE_OF_BIRTH_MONTH_DIGITS = DATE_OF_BIRTH_TEXT.substring(3, 5);
    const DATE_OF_BIRTH_DAY_DIGITS = DATE_OF_BIRTH_TEXT.substring(5, 7);
    let personal_identifier_date_of_birth = `${YEAR}-${DATE_OF_BIRTH_MONTH_DIGITS}-${DATE_OF_BIRTH_DAY_DIGITS}`;
    return personal_identifier_date_of_birth;

}

function IsDateOfBirthFromPersonalIdentifierNumberValid(personal_identifier_date_of_birth) {
    const YEAR = Number.parseInt(personal_identifier_date_of_birth.substring(0, 4));
    const MONTH = Number.parseInt(personal_identifier_date_of_birth.substring(5, 7)) - 1;
    const DAY = Number.parseInt(personal_identifier_date_of_birth.substring(8, 10));

    const DATE_OF_BIRTH = new Date(YEAR, MONTH, DAY);
    if ((DATE_OF_BIRTH.getFullYear() !== YEAR) || (DATE_OF_BIRTH.getMonth() !== MONTH) || (DATE_OF_BIRTH.getDate() !== DAY)) {
        return false;
    }
    const result = IsDateOfBirthValid(DATE_OF_BIRTH);
    if (result)
        return true;
    else
        return false;


}

function CompareDateOfBirths(PERSONALIDETIFICATIONDATEOFBIRTH, DATE_OF_BIRTH_VALUE) {
    const DATE_OF_BIRTH_VALUE_TEXT = DATE_OF_BIRTH_VALUE.toString();
    return DATE_OF_BIRTH_VALUE_TEXT === PERSONALIDETIFICATIONDATEOFBIRTH;
}

function ComputeControlDigit(personalIdentificationCode) {
    let sum = 0;
    const FIRST_CHECKSUM_WEIGHTS = [1, 2, 3, 4, 5, 6, 7, 8, 9, 1];
    const SECOND_CHECKSUM_WEIGHTS = [3, 4, 5, 6, 7, 8, 9, 1, 2, 3];


    for (let i = 0; i < personalIdentificationCode.length - 1; i++) {
        sum += Number.parseInt(personalIdentificationCode.at(i)) * FIRST_CHECKSUM_WEIGHTS[i];
    }
    let computed_control_digit = sum % 11;
    if (computed_control_digit === 10) {
        sum = 0;
        for (let i = 0; i < personalIdentificationCode.length - 1; i++) {
            sum += Number.parseInt(personalIdentificationCode.at(i)) * SECOND_CHECKSUM_WEIGHTS[i];
        }
        computed_control_digit = sum % 11;
        if (computed_control_digit === 10) {
            computed_control_digit = 0;
            return computed_control_digit;
        }
        else
            return computed_control_digit;


    }
    return computed_control_digit;
}

function ValidateControlDigit(personalIdentificationCode, computed_control_number) {
    const PERSONAL_IDENTIFICATIONCODE_CONTROL_DIGIT = personalIdentificationCode.at(-1);
    return Number.parseInt(PERSONAL_IDENTIFICATIONCODE_CONTROL_DIGIT) === computed_control_number;
}

function GetPhoneNumber() {

    const input = document.querySelector("#phone");
    if (!input) {
        return;
    }
    const lang = document.documentElement.lang;


    const initialCountryLookup = async () => {
        // const res = await fetch("https://ipapi.co/json");
        // if (!res.ok) {
        //     throw new Error("Country lookup failed.");
        // }

        // const data = await res.json();
        // return data.country_code.toLowerCase();


    }

    const iti = window.intlTelInput(input, {
        separateDialCode: true,
        initialCountry: "ee",
        countryNameLocale: lang,
        showFlags: true
    })



    input.addEventListener("blur", function () {
        ValidatePhoneNumber(input, iti);
    });

    input.form.addEventListener("submit", function (event) {
        const result = ValidatePhoneNumber(input, iti);

        if (result === false) {
            event.preventDefault();
        }
        else {
            let phoneNumber = iti.getNumber();
            input.value = phoneNumber;
            return input.value;
        }
    });

    input.addEventListener("countrychange", function () {
        if (IsNotEmpty(input.value.trim())) {
            ValidatePhoneNumber(input, iti);
        }
    });
}


function ValidatePhoneNumber(input, iti) {
    const PHONE_NUMBER_ERROR_MESSAGE = input.dataset.phoneErrorMessage;
    const FIELD_NAME = input.labels[0].textContent.trim();
    const PHONE_NUMBER_ERROR_DIV = document.getElementById("error-span");

    if (iti.isValidNumber() === false) {
        PHONE_NUMBER_ERROR_DIV.textContent =
            PHONE_NUMBER_ERROR_MESSAGE.replace("{0}", FIELD_NAME);

        return false;
    }
    else {
        PHONE_NUMBER_ERROR_DIV.textContent = "";
        return true;
    }
}



function getAddress() {
    let container = document.getElementById("InAadressDiv")
    if (!container) {
        return;
    }
    var inAadress = new InAadress({
        container: "InAadressDiv",
        mode: 3,
        ihist: "1993",
        appartment: 1,
        lang: "et"
    });
    document.addEventListener('addressSelected', function (e) {
        debugger;
        let info = e.detail;
        let address_value = document.getElementById("Input_Address");
        let municipality_ehak = document.getElementById("Input_MunicipalityEhakCode");
        let county_ehak = document.getElementById("Input_CountyEhakCode");
        console.log("esimene element:", info[0]);
        let address_ehakov = info[0].ehakov;
        address_value.value = info[0].aadress;
        let address_ehakmk = info[0].ehakmk;

        //      console.log(typeof address_ehakov)
        if (address_ehakov.length < 4 || address_ehakov[0] !== 0) {
            address_ehakov = "0" + address_ehakov;
        }
        if (address_ehakmk.length < 4) {
            address_ehakmk = "00" + address_ehakmk;

        }
        municipality_ehak.value = address_ehakov;
        county_ehak.value = address_ehakmk;

        console.log(address_ehakmk);

    })
}


