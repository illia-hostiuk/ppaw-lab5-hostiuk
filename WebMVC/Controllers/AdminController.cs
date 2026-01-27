using System.Linq;
using System.Web.Mvc;
using Repository_CodeFirst.Data;
using WebMVC.Helpers;

namespace WebMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        public ActionResult Users()
        {
            if (!SessionHelper.IsAdmin)
                return new HttpStatusCodeResult(403);
            
            ViewBag.Roles = _context.Roles.ToList();

            return View(_context.Users.Include("Role").ToList());
        }

        [HttpPost]
        public ActionResult SetRole(int userId, int roleId)
        {
            if (!SessionHelper.IsAdmin)
                return new HttpStatusCodeResult(403);


            var user = _context.Users.Find(userId);
            user.RoleId = roleId;
            _context.SaveChanges();


            return RedirectToAction("Users");
        }
    }
}