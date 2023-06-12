using Instagram.Models;
using Instagram.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Linq;

namespace Instagram.Controllers
{
    [Authorize]
    public class PublicationsController : Controller
    {
        private readonly InstagramContext _context;
        private readonly UserManager<User> _userManager;
        private readonly PublicationService _publicationService;
        private readonly IStringLocalizer<PublicationsController> _localization;

        public PublicationsController(InstagramContext context, UserManager<User> userManager, PublicationService publicationService, IStringLocalizer<PublicationsController> localization)
        {
            _context = context;
            _userManager = userManager;
            _publicationService = publicationService;
            _localization = localization;
        }

        [HttpGet]        
        public IActionResult Index()
        {
            int userIdCheck = Convert.ToInt32(_userManager.GetUserId(User));

            List<int?> subscriptionsUsers = _context.Subscriptions.Where(s => s.CheckUserId == userIdCheck).Select(p => p.SubscriptionUserId).ToList();

            if (subscriptionsUsers.Count == 0)
            {
                ViewBag.NoSubscription = true;
            }
            List<Publication> publications = _publicationService.GetPublication(userIdCheck);

            ViewData["HeaderIndex"] = _localization["HeaderIndex"];
            ViewData["NoSubscriptionIndex"] = _localization["NoSubscriptionIndex"];
            ViewData["TitleIndex"] = _localization["TitleIndex"];

            return View(publications);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["HeaderCreate"] = _localization["HeaderCreate"];

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Publication publication, IFormFile file)
        {
            if (file != null)
            {
                Publication publicCheck = new Publication { Picture = Upload(file) };
            }

            if (ModelState.IsValid)
            {
                int idLoginUser = Convert.ToInt32(_userManager.GetUserId(User));
                User userCountPublic = _context.Users.FirstOrDefault(u => u.Id == idLoginUser);
                userCountPublic.CountPublication += 1;
                _context.Users.Update(userCountPublic);

                publication.CountLike = 0;
                publication.CountReview = 0;
                publication.Picture = Upload(file);
                publication.UserId = idLoginUser;
                _context.Publications.Add(publication);
                await _context.SaveChangesAsync();
                return RedirectToAction("PersonalOffice", "Users", new {area = ""});
            }

            return View(publication);
        }

        [HttpGet]
        public IActionResult OpenPublication(int publicateId)
        {
            int idLoginUser = Convert.ToInt32(_userManager.GetUserId(User));

            
            var checkLike = _context.Likes.FirstOrDefault(s => s.PublicationId == publicateId && s.UserId == idLoginUser);
            var publication = _context.Publications.Include(u => u.User).FirstOrDefault(x => x.Id == publicateId);

            if (publication.UserId == idLoginUser)
            {
                ViewBag.UserId = true;
            }

            if (checkLike == null)
            {
                ViewBag.CheckLike = true;
            }

            List<Review> reviews = _context.Reviews.Include(u => u.User).Where(r => r.PublicationId == publicateId).OrderBy(s => s.Id).ToList();
            ViewBag.Rev = reviews;

            ViewData["TitlePublication"] = _localization["TitlePublication"];
            ViewData["BtnEditPublication"] = _localization["BtnEditPublication"];
            ViewData["LikePublication"] = _localization["LikePublication"];
            ViewData["CommentPublication"] = _localization["CommentPublication"];
            ViewData["DescriptionPublication"] = _localization["DescriptionPublication"];
            ViewData["DatePublication"] = _localization["DatePublication"];
            ViewData["MassegPublication"] = _localization["MassegPublication"];
            ViewData["SendPublication"] = _localization["SendPublication"];

            return View(publication);
        }

        [HttpPost]
        public IActionResult ReviewPublication(string descriptionReview, int publicId)
        {
            if(descriptionReview == null)
            {
                return RedirectToAction("OpenPublication", new { publicateId = publicId });
            }

            Review review = new Review
            {
                ReviewDescription = descriptionReview,
                PublicationId = publicId,
                UserId = Convert.ToInt32(_userManager.GetUserId(User))
            };

            var publication = _context.Publications.FirstOrDefault(x => x.Id == publicId);
            publication.CountReview += 1;
            _context.Publications.Update(publication);

            _context.Reviews.Add(review);
            _context.SaveChanges();

            return RedirectToAction("OpenPublication", new { publicateId = publicId });
        }

        [HttpPost]
        public IActionResult LikePublication(int likePublicateId, bool likeOrDislike)
        {
            int idLoginUser = Convert.ToInt32(_userManager.GetUserId(User));

            Publication publicationsLike = _context.Publications.FirstOrDefault(u => u.Id == likePublicateId);

            if(likeOrDislike == true)
            {
                Like likes = new Like { PublicationId = likePublicateId, UserId = idLoginUser };
                publicationsLike.CountLike += 1;
                _context.Likes.Add(likes);
            }
            else
            {
                var checkLike = _context.Likes.FirstOrDefault(s => s.PublicationId == likePublicateId && s.UserId == idLoginUser);
                publicationsLike.CountLike -= 1;
                _context.Likes.Remove(checkLike);
            }
            _context.Publications.Update(publicationsLike);
            _context.SaveChanges();

            return RedirectToAction("OpenPublication", new { publicateId = likePublicateId });
        }

        public string Upload(IFormFile file)
        {
            string nameFail = DateTime.Now.ToString("yyyy.MM.dd-HH-mm-ss") + file.FileName;
            var uploadPath = $"{Directory.GetCurrentDirectory()}/wwwroot/PublicFoto/{nameFail}";

            using (var fileStream = new FileStream(uploadPath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }
            string filePath = $"/PublicFoto/{nameFail}";
            return filePath;
        }

        [HttpPost]
        public IActionResult Delet(int publicationId)
        {
            if (publicationId != null)
            {
                var publication = _context.Publications.FirstOrDefault(p => p.Id == publicationId);

                if (publication != null)
                {
                    int idLoginUser = Convert.ToInt32(_userManager.GetUserId(User));
                    User userCountPublic = _context.Users.FirstOrDefault(u => u.Id == idLoginUser);
                    userCountPublic.CountPublication -= 1;
                    _context.Users.Update(userCountPublic);

                    _context.Publications.Remove(publication);
                    _context.SaveChanges();
                    return RedirectToAction("PersonalOffice", "Users", new { area = "" });
                }
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int editId, string cangeText)
        {
            if (editId != null)
            {
                var publication = _context.Publications.FirstOrDefault(p => p.Id == editId);

                if (publication != null)
                {
                    publication.Description = cangeText;
                    _context.Publications.Update(publication);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("OpenPublication", new { publicateId = editId });
                }
            }
            return NotFound();
        }
    }
}
