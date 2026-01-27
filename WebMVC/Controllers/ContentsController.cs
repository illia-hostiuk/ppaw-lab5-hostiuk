using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using LibrarieModele.Models;
using Repository_CodeFirst;
using Repository_CodeFirst.Data;
using WebMVC.Helpers;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    public class ContentsController : Controller
    {
        private readonly ContentAccessor _contentAccessor = new ContentAccessor();
        
        private int CurrentUserId => SessionHelper.CurrentUser?.Id ?? 0;

        public ActionResult Index()
        {
            var viewedIds = new List<int>();
            
            if (SessionHelper.IsAuthenticated)
            {
                using (var ctx = new AppDbContext())
                {
                    viewedIds = ctx.ContentViews
                        .Where(v => v.UserId == CurrentUserId)
                        .Select(v => v.ContentId)
                        .Distinct()
                        .ToList();
                }
            }

            var contents = _contentAccessor.GetAll()
                .Where(c => c.IsPublished)
                .Select(c => new ContentViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    AccessLevel = c.AccessLevel,
                    IsPublished = c.IsPublished,
                    IsViewed = viewedIds.Contains(c.Id)
                })
                .ToList();

            return View(contents);
        }


        public ActionResult Details(int id)
        {
            if (!SessionHelper.IsAuthenticated)
                return RedirectToAction("Login", "Account");
            try
            {
                var content = _contentAccessor.GetByIdForUser(id, CurrentUserId);


                if (content == null)
                    return HttpNotFound();


                var model = new ContentViewModel
                {
                    Id = content.Id,
                    Title = content.Title,
                    Body = content.Body,
                    AccessLevel = content.AccessLevel,
                    IsPublished = content.IsPublished
                };
                using (var ctx = new AppDbContext())
                {
                    model.ViewsUsed = ctx.ContentViews
                        .Where(v => v.UserId == CurrentUserId)
                        .Select(v => v.ContentId)
                        .Distinct()
                        .Count();


                    model.ViewsLimit = ctx.Users
                        .Include("Role")
                        .Where(u => u.Id == CurrentUserId)
                        .Select(u => u.Role.ContentViewLimit)
                        .First();
                }


                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                // view limit reached
                return View("AccessDenied");
            }
            catch (Exception)
            {
                return new HttpStatusCodeResult(500);
            }
        }


        // ===== ADMIN / AUTHOR =====
        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ContentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);


            var content = new Content
            {
                Title = model.Title,
                Body = model.Body,
                AccessLevel = model.AccessLevel,
                IsPublished = model.IsPublished,
                AuthorId = CurrentUserId
            };


            _contentAccessor.Add(content);
            return RedirectToAction("Index");
        }


        public ActionResult Edit(int id)
        {
            var content = _contentAccessor.GetAll().FirstOrDefault(c => c.Id == id);
            if (content == null)
                return HttpNotFound();


            var model = new ContentViewModel
            {
                Id = content.Id,
                Title = content.Title,
                Body = content.Body,
                AccessLevel = content.AccessLevel,
                IsPublished = content.IsPublished
            };


            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ContentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);


            var content = new Content
            {
                Id = model.Id,
                Title = model.Title,
                Body = model.Body,
                AccessLevel = model.AccessLevel,
                IsPublished = model.IsPublished
            };


            _contentAccessor.Update(content);
            return RedirectToAction("Index");
        }
    }
}
