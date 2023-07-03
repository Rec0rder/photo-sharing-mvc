using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Instagram.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Instagram.Services;

namespace Instagram.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly InstagramContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IStringLocalizer<PublicationsController> _localization;
        private readonly EmailService _emailService;

        public UsersController(InstagramContext context, UserManager<User> userManager, IStringLocalizer<PublicationsController> localization, EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _localization = localization;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Search(string searchText)
        {
            List<User> users = new();

            if (searchText != null)
            {
                users.AddRange(_context.Users.Where(l => EF.Functions.Like(l.UserName.ToLower(), $"%{searchText.ToLower()}%")));
                users.AddRange(_context.Users.Where(n => EF.Functions.Like(n.Name.ToLower(), $"%{searchText.ToLower()}%")));
                users.AddRange(_context.Users.Where(n => EF.Functions.Like(n.Description.ToLower(), $"%{searchText.ToLower()}%")));
                users.AddRange(_context.Users.Where(e => EF.Functions.Like(e.Email.ToLower(), $"%{searchText.ToLower()}%")));
            }

            return View(users.Distinct());
        }

        [HttpGet]
        public IActionResult PersonalOffice(int userSearchId)
        {
            int loginUserId = Convert.ToInt32(_userManager.GetUserId(User));
            User user = new();

            if (userSearchId == 0 || userSearchId == loginUserId)
            {
                user = _context.Users.FirstOrDefault(u => u.Id == loginUserId);
                ViewBag.CheckNumber = 1;
            }
            else
            {
                user = _context.Users.FirstOrDefault(u => u.Id == userSearchId);

                var checkSub = _context.Subscriptions.FirstOrDefault(s => s.SubscriptionUserId == userSearchId && s.CheckUserId == loginUserId);

                if (checkSub == null)
                {
                    ViewBag.CheckNumber = 0;
                }
            }

            List<Publication> publications = _context.Publications.Where(z => z.UserId == user.Id).ToList();
            ViewBag.PublicationsAll = publications;

            return View(user);
        }

        [HttpPost]
        public IActionResult SubscribUser(int subId, bool subscribeOrUnsubscribe)
        {
            
            int idLoginUser = Convert.ToInt32(_userManager.GetUserId(User));
            User loginUser = _context.Users.FirstOrDefault(u => u.Id == idLoginUser);
            User subscriptionUser = _context.Users.FirstOrDefault(u => u.Id == subId);

            if (subscribeOrUnsubscribe == true)
            {
                loginUser.CountSubscription += 1;

                subscriptionUser.CountSubscriber += 1;

                Subscription subscription = new Subscription { CheckUserId = idLoginUser, SubscriptionUserId = subId };
                _context.Subscriptions.Add(subscription);
            }
            else
            {
                loginUser.CountSubscription -= 1;

                subscriptionUser.CountSubscriber -= 1;

                var checkSub = _context.Subscriptions.FirstOrDefault(s => s.SubscriptionUserId == subId && s.CheckUserId == idLoginUser);
                _context.Subscriptions.Remove(checkSub);
            }

            _context.Users.Update(subscriptionUser);
            _context.Users.Update(loginUser);

            _context.SaveChanges();

            return RedirectToAction("PersonalOffice", new { userSearchId = subId });
        }

        [HttpPost]
        public async Task<IActionResult> SendDataUserEmail(int sendId)
        {
            User user = _context.Users.FirstOrDefault(u => u.Id == sendId);
            int? summLike = _context.Publications.Where(p => p.UserId == sendId).Sum(p => p.CountLike);

            string textMessage = $"Информация о Вашем профиле: " +
                $"\nВаш логин: {user.Name}.\nВаша почта: {user.Email}.\nКолличество подписчиков: {user.CountSubscriber}.\nКолличество подписок: {user.CountSubscription}." +
                $"\nКолличество публикаций: {user.CountPublication}.\nКолличество лайков: {summLike}";
            await _emailService.SendEmail(user.Email, "Ваши данные с сайта Instagramm", textMessage);

            return Json(true);
        }

        private bool UserExists(int id)
        {
          return (_context.Users?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
