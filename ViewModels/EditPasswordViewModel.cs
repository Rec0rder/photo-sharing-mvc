using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.ViewModels
{
    public class EditPasswordViewModel
    {
        [Required(ErrorMessage = "FieldNecessarily")]
        [Display(Name = "CreatePswDisplay")]
        public string? OldPassword { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [DataType(DataType.Password)]
        [Display(Name = "Введите новый пароль")]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "FieldNecessarily")]
        [DataType(DataType.Password)]
        [Display(Name = "RepeatPswDisplay")]
        [Compare("NewPassword", ErrorMessage = "PswnotMatchCompare")]
        public string? ConfirmPassword { get; set; }

    }
}
