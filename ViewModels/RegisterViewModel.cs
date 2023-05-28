using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Логин*")]
        [Remote(action: "CheckLogin", controller: "Validation", ErrorMessage = "Такой логин существует")]
        public string UserName { get; set; }

        [Required]
        [Display(Name = "Email*")]
        [EmailAddress]
        [Remote(action: "CheckEmail", controller: "Validation", ErrorMessage = "Такая почта уже зарегистрирована")]
        public string? Email { get; set; }

        [Display(Name = "Аватар*")]
        public string? Avatar { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Придумайте пароль*")]
        public string? Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Повторите пароль*")]
        [Compare("Password", ErrorMessage = "Пароль не совпадает!")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "Имя")]
        public string? Name { get; set; }

        [Display(Name = "Информация о Вас")]
        public string? Description { get; set; }

        [Display(Name = "Номер телефона")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Пол")]
        public string? Gender { get; set; }
    }
}
