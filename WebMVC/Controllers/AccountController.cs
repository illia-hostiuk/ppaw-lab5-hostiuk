using System.Linq;
using System.Web.Mvc;
using LibrarieModele.Models;
using Repository_CodeFirst.Data;
using WebMVC.Helpers;

namespace WebMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();


        public ActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.PasswordHash == password);


            if (user == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }


            SessionHelper.CurrentUser = user;
            return RedirectToAction("Index", "Contents");
        }


        public ActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Register(string username, string email, string password)
        {
            if (_context.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "User already exists";
                return View();
            }


            var userRole = _context.Roles.First(r => r.Name == "User");


            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = password,
                RoleId = userRole.Id,
                IsActive = true
            };


            _context.Users.Add(user);
            _context.SaveChanges();


            SessionHelper.CurrentUser = user;
            return RedirectToAction("Index", "Contents");
        }


        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}