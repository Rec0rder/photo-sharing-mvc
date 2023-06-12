using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "FieldNecessarily")]
        [Display(Name = "EnterLoginOrEmail")]
        public string LoginOrEmail { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [ValidateNever]
        public string ReturnUrl { get; set;}
    }
}
