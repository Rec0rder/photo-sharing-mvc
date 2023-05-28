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

namespace Instagram.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly InstagramContext _context;
        private readonly UserManager<User> _userManager;

        public UsersController(InstagramContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Avatar,Description,Gender,CountSubscriber,CountSubscription,CountPublication,Id,UserName,NormalizedUserName,Email,NormalizedEmail,EmailConfirmed,PasswordHash,SecurityStamp,ConcurrencyStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnd,LockoutEnabled,AccessFailedCount")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Search(string login, string email, string name, string description)
        {
            List<User> users = new();

            if (login != null)
            {
                users.AddRange(_context.Users.Where(l => EF.Functions.Like(l.UserName.ToLower(), $"%{login.ToLower()}%")));
            }

            if (email != null)
            {
                users.AddRange(_context.Users.Where(e => e.Email.ToLower() == email.ToLower()));
            }

            if (name != null)
            {
                users.AddRange(_context.Users.Where(n => EF.Functions.Like(n.Name.ToLower(), $"%{name.ToLower()}%")));
            }

            if (description != null)
            {
                users.AddRange(_context.Users.Where(n => EF.Functions.Like(n.Description.ToLower(), $"%{description.ToLower()}%")));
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

        private bool UserExists(int id)
        {
          return (_context.Users?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
