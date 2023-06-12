using Instagram.Models;
using Instagram.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, RoleManager<IdentityRole<int>> roleManager, IStringLocalizer<PublicationsController> localization)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _localization = localization;
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewData["TitleRegister"] = _localization["TitleRegister"];
            ViewData["InfoRegister"] = _localization["InfoRegister"];
            ViewData["BtnRegisterInRegister"] = _localization["BtnRegisterInRegister"];
            ViewData["MaleRegister"] = _localization["MaleRegister"];
            ViewData["FemaleRegister"] = _localization["FemaleRegister"];
            ViewData["AverageRegister"] = _localization["AverageRegister"];
            ViewData["AllRegister"] = _localization["AllRegister"];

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
            ViewData["EnterLogin"] = _localization["EnterLogin"];
            ViewData["EntranceLogin"] = _localization["EntranceLogin"];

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
                    ModelState.AddModelError("", "Логин или почта не существуют!");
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
                ModelState.AddModelError("", "Неправильный логин и (или) пароль");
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
