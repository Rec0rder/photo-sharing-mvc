using Instagram.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Instagram.Controllers
{
    public class ValidationController : Controller
    {
        private readonly InstagramContext _context;
        public ValidationController(InstagramContext context)
        {
            _context = context;
        }

        [AcceptVerbs("GET", "POST")]
        public bool CheckLogin(string userName)
        {
            return !_context.Users.Any(u => u.UserName == userName);
        }

        [AcceptVerbs("GET", "POST")]
        public bool CheckEmail(string email)
        {
            return !_context.Users.Any(u => u.Email == email);
        }
    }
}
