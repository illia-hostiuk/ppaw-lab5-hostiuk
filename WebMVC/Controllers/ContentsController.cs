using System.Linq;
using System.Web.Mvc;
using LibrarieModele.Models;
using Repository_CodeFirst;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    public class ContentsController : Controller
    {
        private readonly ContentAccessor _contentAccessor = new ContentAccessor();

        public ActionResult Index()
        {
            var contents = _contentAccessor.GetAll()
                .Select(c => new ContentViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    AccessLevel = c.AccessLevel,
                    IsPublished = c.IsPublished
                }).ToList();

            return View(contents);
        }

        public ActionResult Details(int id)
        {
            var content = _contentAccessor.GetById(id);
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
                AuthorId = 1 // demo user
            };

            _contentAccessor.Add(content);
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var content = _contentAccessor.GetById(id);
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

            var content = _contentAccessor.GetById(model.Id);
            if (content == null)
                return HttpNotFound();

            content.Title = model.Title;
            content.Body = model.Body;
            content.AccessLevel = model.AccessLevel;
            content.IsPublished = model.IsPublished;

            _contentAccessor.Update(content);
            return RedirectToAction("Index");
        }
    }
}
