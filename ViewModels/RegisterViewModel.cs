using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "FieldNecessarily")]
        [Display(Name = "LoginDisplay")]
        [Remote(action: "CheckLogin", controller: "Validation", ErrorMessage = "LoginExistRemote")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [Display(Name = "Email *")]
        [EmailAddress]
        [Remote(action: "CheckEmail", controller: "Validation", ErrorMessage = "EmailExistRemote")]
        public string? Email { get; set; }

        [Display(Name = "AvatarDisplay")]
        public string? Avatar { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [DataType(DataType.Password)]
        [Display(Name = "CreatePswDisplay")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [DataType(DataType.Password)]
        [Display(Name = "RepeatPswDisplay")]
        [Compare("Password", ErrorMessage = "PswnotMatchCompare")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "NameDisplay")]
        public string? Name { get; set; }

        [Display(Name = "InfoAboutYouDisplay")]
        public string? Description { get; set; }

        [Display(Name = "PhoneNumberDisplay")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "GenderDisplay")]
        public string? Gender { get; set; }
    }
}
