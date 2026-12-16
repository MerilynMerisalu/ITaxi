// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using App.BLL;
using App.BLL.DTO.AdminArea;
using App.Contracts.BLL;
using App.Domain;
using App.Domain.Identity;
using App.Resources.Areas.Identity.Pages.Account;
using Base.Resources;
using EstonianPersonalCode.Core;
using Google.Apis.PeopleService.v1.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace WebApp.Areas.Identity.Pages.Account;

/// <summary>
/// Register admin model controller
/// </summary>
public class RegisterAdminModel : PageModel
{
    private readonly IAppBLL _appBLL;
    private readonly IEmailSender _emailSender;
    private readonly IUserEmailStore<AppUser> _emailStore;
    private readonly ILogger<RegisterAdminModel> _logger;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUserStore<AppUser> _userStore;

    /// <summary>
    /// Register admin model constructor
    /// </summary>
    /// <param name="userManager">Manager for the user's</param>
    /// <param name="userStore">Store for the user's</param>
    /// <param name="signInManager">Manager for the sign in</param>
    /// <param name="logger">Logger for the register admin</param>
    /// <param name="emailSender">Email sender for the admin</param>
    /// <param name="appBLL">AppBLL</param>
    public RegisterAdminModel(
        UserManager<AppUser> userManager,
        IUserStore<AppUser> userStore,
        SignInManager<AppUser> signInManager,
        ILogger<RegisterAdminModel> logger,
        IEmailSender emailSender, IAppBLL appBLL)
    {
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _appBLL = appBLL;
        PreSelectedCountry = appBLL.Countries.GetCountryByISOCodeCca2("EE");
        Countries = new SelectList(_appBLL.Countries.GetAllCountriesWhereIsRegisterSupported(showDeleted: false, showIgnored: false),
            nameof(CountryDTO.Id), nameof(CountryDTO.CountryName), PreSelectedCountry?.Id);
        if (PreSelectedCountry == null)
        {
            Counties = new SelectList(Enumerable.Empty<CountyDTO>(),
            nameof(CountyDTO.Id), nameof(CountyDTO.CountyName));
        }
    }
        //else
        //{
        //    Counties = new(appBLL.Counties.GetAllCountiesOrderedByCountyNameByCountryId(PreSelectedCountry.Id), nameof(CountyDTO.Id), nameof(CountyDTO.CountyName));
        //}
      
    //    Municipalities = new SelectList(Enumerable.Empty<MunicipalityDTO>(), 
    //        nameof(MunicipalityDTO.Id), nameof(MunicipalityDTO.Name));
    //    Localities = new SelectList(Enumerable.Empty<LocalityDTO>(), nameof(LocalityDTO.Id), nameof(LocalityDTO.LocalityName));
        
    //}

    /// <summary>
    /// List of countries
    /// </summary>

    public SelectList? Countries { get; set; }
    /// <summary>
    /// Preselected country
    /// </summary>
    public CountryDTO? PreSelectedCountry { get; set; }


    /// <summary>
    /// List of counties
    /// </summary>

    public SelectList? Counties { get; set; }


    /// <summary>
    /// List of municipalities
    /// </summary>

    public SelectList? Municipalities { get; set; }


    /// <summary>
    /// List of localities
    /// </summary>
    public SelectList? Localities { get; set; }


    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [BindProperty]
    public InputModel Input { get; set; } = default!;

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public string? ReturnUrl { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public IList<AuthenticationScheme>? ExternalLogins { get; set; }


    /// <summary>
    /// On get async method for admin registration
    /// </summary>
    /// <param name="returnUrl">Return url</param>
    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
    }

    

    //public async Task<IActionResult> OnGetSetDropDownCountiesListAsync(Guid countryId)
    //{
    //    var result = await _appBLL.Counties.GetAllCountiesOrderedByCountyNameByCountryIdAsync(countryId, showDeleted: false, showIgnored: false);
    //    var counties = result.Select(c => new
    //    {
    //        text = c.CountyName,
    //        value = c.Id
    //    });
    //    return new JsonResult(counties);
    //}

    //public async Task<IActionResult> OnGetSetDropDownMunicipalitiesListAsync( Guid countyId)
    //{
    //    // Select the Counties for the currently selected CountryId
    //    var cities = await _appBLL.Municipalities.GetMunicipalitiesByCountyIdAsync(countyId);
    //    var result = cities.Select(c => new
    //    {
    //        value = c.Id,
    //        text = c.Name
    //    });

    //    return new JsonResult(result);
    //}

    public void DateOfBirthValidation()
    {
        bool isDateOfBirthValid = _appBLL.AppUsers.ValidateUsersDateOfBirthIsEarlierThanToday(Input.DateOfBirth);
        if (!isDateOfBirthValid)
        {
          ModelState.AddModelError(nameof(Input.DateOfBirth), Register.DateOfBirthLaterThanTodayError);
              
        }

        
    }

    public void ValidatePersonalIdentifierCode() 
    {
        var validationResult = EstonianPersonalCodeValidator.Validate(Input.PersonalIdentifier);

        if (!validationResult.IsValid )
        {
            if (validationResult.Error == EstonianPersonalCodeValidationError.InvalidLength)
            {
                ModelState.AddModelError("Input.PersonalIdentifierCode",
                    string.Format(Common.StringLengthAttributeErrorMessage, 11, 11));
            }
            else if (validationResult.Error == EstonianPersonalCodeValidationError.ContainsNonDigits)
            {
                ModelState.AddModelError("Input.PersonalIdentifierCode", 
                    string.Format(Common.ErrorMessageOnlyDigits, AdminRegister.PersonalIdentifier));
            }
            else
            {
                ModelState.AddModelError("Input.PersonalIdentifierCode", Register.PersonalIdentificationCodeControlDigitError);
            }
        }
        else
        {
            ValidateSelectedDateOfBirth(validationResult.DateOfBirth);
        }
       

    }

    public void ValidateSelectedDateOfBirth(DateOnly? personalIdentifierDateOfBirth)
    {
        var result = _appBLL.AppUsers.ValidateUsersChosenDateOfBirth(chosenDateOfBirth: DateOnly.FromDateTime(Input.DateOfBirth), dateOfBirthFromPersonalIdentifierCode: personalIdentifierDateOfBirth.Value);
        if (!result)
        {
            ModelState.AddModelError("Input.DateOfBirth", Register.PersonalIdentifierDateOfBirthAndSelectedDateMismatch);
        }
    }

    public void GenderValueValidation()
    {
        var genderFromPersonalIdentifierCode = int.Parse(Input.PersonalIdentifier[0].ToString());
        bool isGenderValid = _appBLL.AppUsers.ValidateUsersGender(Input.Gender, genderFromPersonalIdentifierCode);
        if (!isGenderValid)
        {
            ModelState.AddModelError("Input.Gender", Register.GenderError);
        }
    }
    public void AgeValidation()
    {
        bool isAgeValid = _appBLL.AppUsers.ValidateAge(Input.DateOfBirth);
        if (!isAgeValid)
        {
            ModelState.AddModelError(nameof(Input.DateOfBirth), Register.MinimumRegistrationAgeError);

        }
    }

    /// <summary>
    /// On post async method for admin registration
    /// </summary>
    /// <param name="returnUrl">Return url</param>
    /// <returns>Url</returns>
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        GenderValueValidation();
        DateOfBirthValidation();
        AgeValidation();
        ValidatePersonalIdentifierCode();
        if (Input.MunicipalityEhakCode == null)
        {
            ModelState.AddModelError(key: nameof(Input.MunicipalityEhakCode), errorMessage: nameof(Register.ChooseAddressFromDropdownListError));
        }
        
        //var municipalityId = await _appBLL.Municipalities.GetMunicipalityIdByEhakCodeAsync(Input.MunicipalityEhakCode!);
        //if (Input.CountyEhakCode == null)
        //{
        //    ModelState.AddModelError(key: nameof(Input.CountyEhakCode), errorMessage: nameof(Register.ChooseAddressFromDropdownListError));
        //}
        var county = await _appBLL.Counties.GetCountyByEHAKCodeAsync(Input.CountyEhakCode!);
        if (county == null)
        {
            ModelState.AddModelError(key: nameof(Input.MunicipalityEhakCode), errorMessage: nameof(Register.ChooseAddressFromDropdownListError));
        }
       /* if (!municipalityId.HasValue)
        {
            ModelState.AddModelError(key: nameof(Input.MunicipalityEhakCode), errorMessage: nameof(Register.ChooseAddressFromDropdownListError));
        }*/
        
         if (ModelState.IsValid)
            {

                var user = new AppUser
                {
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    Gender = Input.Gender,
                    DateOfBirth = Input.DateOfBirth,
                    PersonalIdentifierCode = Input.PersonalIdentifier!,
                    CountryId = Input.CountryId,
                    CountyId = county!.Id,
                //    MunicipalityId = municipalityId!.Value,
                    Address = Input.Address,
                    PhoneNumber = Input.PhoneNumber,
                    IsActive = true,
                    Email = Input.Email,
                    EmailConfirmed = true
                };

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.Password);
                result = await _userManager.AddClaimAsync(user, new Claim("aspnet.firstname", user.FirstName));
                result = await _userManager.AddClaimAsync(user, new Claim("aspnet.lastname", user.LastName));

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        null,
                        new { area = "Identity", userId, code, returnUrl },
                        Request.Scheme);

                    await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl!)}'>clicking here</a>.");

                    await _userManager.AddToRoleAsync(user, nameof(Admin));
                    await _appBLL.SaveChangesAsync();
                    var admin = new AdminDTO()
                    {
                        AppUserId = user.Id,
                    };
                    _appBLL.Admins.Add(admin);
                    await _appBLL.SaveChangesAsync();
                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });

                    await _signInManager.SignInAsync(user, false);
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    
    private AppUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<AppUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(AppUser)}'. " +
                                                $"Ensure that '{nameof(AppUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                                                "override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
        }
    }

    private IUserEmailStore<AppUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
            throw new NotSupportedException("The default UI requires a user store with email support.");
        return (IUserEmailStore<AppUser>) _userStore;
    }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public class InputModel
    {
        /// <summary>
        /// Admin first name
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [MaxLength(50, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "ErrorMessageMaxLength")]
        [StringLength(50, MinimumLength = 1)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(FirstName))]
        public string FirstName { get; set; } = default!;

        /// <summary>
        /// Admin last name
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [MaxLength(50, ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "ErrorMessageMaxLength")]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(LastName))]
        public string LastName { get; set; } = default!;


        /// <summary>
        /// Admin gender
        /// </summary>
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(Gender))]
        [EnumDataType(typeof(App.Enum.Enum.Gender))]
        public App.Enum.Enum.Gender Gender { get; set; }

        /// <summary>
        /// Admin date of birth
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.Date)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(DateOfBirth))]
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Admin personal identifier
        /// </summary>
        [StringLength(50)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(PersonalIdentifier))]
        public string? PersonalIdentifier { get; set; }
        /// <summary>
        /// Country id for admin
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        
        [Display(ResourceType = typeof(Register), Name = "Country")]
        public Guid CountryId { get; set; }

        

        /// <summary>
        /// County id for admin
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]

        [Display(ResourceType = typeof(Register), Name = "County")]
        public Guid CountyId { get; set; }
        /// <summary>
        /// Selected county ehak code
        /// </summary>
        public string? CountyEhakCode { get; set; }

        /// <summary>
        /// Municipality id for admin
        /// </summary>
        [DataType(DataType.Text)]
        [Display(ResourceType = typeof(Register), Name = "Municipality")]
        public Guid MunicipalityId { get; set; }

        /// <summary>
        /// Selected municipality ehak code
        /// </summary>
        public string? MunicipalityEhakCode { get; set; }
        /// <summary>
        /// Locality id for admin
        /// </summary>
        [DataType(DataType.Text)]
        [Display(ResourceType = typeof(Register), Name = "Locality")]
        public Guid LocalityId { get; set; }


        /// <summary>
        /// Admin address
        /// </summary>
        [DataType(DataType.Text)]
        [StringLength(72, MinimumLength = 2, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(Register), Name = nameof(Address))]
        public string Address { get; set; } = default!;

        /// <summary>
        /// Admin phone number
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.PhoneNumber)]
        [MaxLength(50, ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "ErrorMessageMaxLength")]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(PhoneNumber))]
        public string PhoneNumber { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [EmailAddress(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "ErrorMessageEmail")]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(Email))]
        public string Email { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(Password))]
        public string Password { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.Password)]
        [Display(ResourceType = typeof(Common), Name = nameof(ConfirmPassword))]
        [Compare(nameof(Password), ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "ErrorMessageComparePasswords"
        )]
        public string ConfirmPassword { get; set; } = default!;
        
    }
}