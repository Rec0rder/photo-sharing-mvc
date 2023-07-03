using Instagram.Models;
using Instagram.Services;
using Instagram.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using static System.Net.Mime.MediaTypeNames;

namespace Instagram.Controllers
{   
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IStringLocalizer<PublicationsController> _localization;
        private readonly EmailService _emailService;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, RoleManager<IdentityRole<int>> roleManager, IStringLocalizer<PublicationsController> localization, EmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _localization = localization;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model, IFormFile file)
        {
            if(file != null)
            {
                User newValid = new User { Avatar = Upload(file) };
            }

            if (ModelState.IsValid)
            {
                User newUser = new User
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Avatar = Upload(file),
                    Name = model.Name,
                    Description = model.Description,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender
                };

                var result = await _userManager.CreateAsync(newUser, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(newUser, "user");
                    await _signInManager.SignInAsync(newUser, false);
                    string textMessage = $"Вы зарегистрировались в Instagram.\nВаш логин: {model.UserName}.\nВаш пароль: {model.Password}.\nСсылка на Ваш профиль: https://localhost:7196/Users/PersonalOffice";
                    await _emailService.SendEmail(newUser.Email, "Регистрация в Instagram", textMessage);
                    return RedirectToAction("Index", "Publications");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                User? userEmail = await _userManager.FindByEmailAsync(model.LoginOrEmail);
                User? userLogin = await _userManager.FindByNameAsync(model.LoginOrEmail);

                var resultLoginOrEmail = userEmail ?? userLogin;

                if(resultLoginOrEmail == null)
                {
                    ModelState.AddModelError("", _localization.GetString("ErrorLoginOrEmail"));
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(resultLoginOrEmail, model.Password, false, false);
                if (result.Succeeded)
                {
                    if(!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return Redirect(model.ReturnUrl);
                    }

                    return RedirectToAction("Index", "Publications");
                }
                ModelState.AddModelError("", _localization.GetString("WrongLoginOrEmail"));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOff()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Publications");
        }

        [HttpGet]
        public IActionResult EditPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditPassword(EditPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.FindByIdAsync(_userManager.GetUserId(User));
                if (user != null)
                {
                    IdentityResult result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        string textMessage = $"Ваш пароль изменен. Новый пароль: {model.NewPassword}";
                        await _emailService.SendEmail(user.Email, "Изменение пароля", textMessage);
                        return RedirectToAction("PersonalOffice", "Users", new { area = "" });
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Пользователь не найден");
                }
            }
            return View(model);
        }

        public string Upload(IFormFile file)
        {
            string nameFail = DateTime.Now.ToString("yyyy.MM.dd-HH-mm-ss") + file.FileName;
            var uploadPath = $"{Directory.GetCurrentDirectory()}/wwwroot/Avatars/{nameFail}";

            using (var fileStream = new FileStream(uploadPath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }
            string filePath = $"/Avatars/{nameFail}";
            return filePath;
        }
    }
}
