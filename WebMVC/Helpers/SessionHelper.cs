using System.Web;
using LibrarieModele.Models;

namespace WebMVC.Helpers
{
    public static class SessionHelper
    {
        public static User CurrentUser
        {
            get => HttpContext.Current.Session["User"] as User;
            set => HttpContext.Current.Session["User"] = value;
        }


        public static bool IsAuthenticated => CurrentUser != null;


        public static bool IsAdmin =>
            CurrentUser?.Role?.Name == "ADMIN";
    }
}