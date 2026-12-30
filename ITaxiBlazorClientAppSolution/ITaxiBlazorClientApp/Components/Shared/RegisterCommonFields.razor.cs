using App.Enum.Enum;
using App.Resources.Areas.Identity.Pages.Account;
using Base.Resources;
using EstonianPersonalCode.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace ITaxiBlazorClientApp.Components.Shared
{
    public partial class RegisterCommonFields
    {
        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
        ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(CustomerRegister), Name = nameof(FirstName))]
        public string FirstName { get; set; } = default!;

        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(CustomerRegister), Name = nameof(LastName))]
        public string LastName { get; set; } = default!;
        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [EnumDataType(typeof(Gender))]
        [Display(ResourceType = typeof(Common), Name = nameof(Gender))]
        public Gender? Gender { get; set; }

        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [PersonalIdentifierCode]
        [Display(ResourceType = typeof(Register), Name = nameof(Register.PersonalIdentifierCode))]
        public string? PersonalIdentifierCode { get; set; }
        [Display(ResourceType = typeof(Register), Name = nameof(Register.DateOfBirth))]
        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [Display(ResourceType = typeof(Register), Name = "Country")]
        public Guid CountryId { get; set; }
        /*[Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [Display(ResourceType = typeof(App.Resources.Areas.Identity.Pages.Account.Register), Name = "County")]
        public Guid CountyId { get; set; }
    */
        //[Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        //[Display(ResourceType = typeof(App.Resources.Areas.Identity.Pages.Account.Register), Name = "Municipality")]
        //public Guid MunicipalityId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        //[Display(ResourceType = typeof(App.Resources.Areas.Identity.Pages.Account.Register), Name = "Locality")]
        //public Guid LocalityId { get; set; }

        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [Display(ResourceType = typeof(Register), Name = nameof(Address))]
        public string Address { get; set; } = default!;


        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        public string PhoneNumber { get; set; } = default!;

        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [DataType(DataType.EmailAddress)]
        [StringLength(50, MinimumLength = 1, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage")]
        [EmailAddress(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = nameof(Common.ErrorMessageEmail))]

        public string Email { get; set; } = default!;


        [Required(ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(Common),
            ErrorMessageResourceName = "StringLengthAttributeErrorMessage",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(Password))]
        public string Password { get; set; } = default!;

        [Required(ErrorMessageResourceType = typeof(Common),
           ErrorMessageResourceName = "RequiredAttributeErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(Common),
           ErrorMessageResourceName = "StringLengthAttributeErrorMessage",
           MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(ResourceType = typeof(AdminRegister), Name = nameof(ConfirmPassword))]
        [Compare(nameof(Password), ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = nameof(Common.ErrorMessageComparePasswords))]
        public string ConfirmPassword { get; set; } = default!;
    }
}
