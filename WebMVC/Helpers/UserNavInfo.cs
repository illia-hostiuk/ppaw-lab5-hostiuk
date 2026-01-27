using System.Linq;
using Repository_CodeFirst.Data;

namespace WebMVC.Helpers
{
    public class UserNavInfo
    {
        public string Email { get; set; }
        public string RoleName { get; set; }
        public int ViewsUsed { get; set; }
        public int ViewsLimit { get; set; }
    }


    public static class NavInfoHelper
    {
        public static UserNavInfo GetNavInfo()
        {
            var user = SessionHelper.CurrentUser;
            if (user == null) return null;


            using (var ctx = new AppDbContext())
            {
                var used = ctx.ContentViews
                    .Count(v => v.UserId == user.Id);


                var dbUser = ctx.Users.Include("Role").First(u => u.Id == user.Id);


                return new UserNavInfo
                {
                    Email = dbUser.Email,
                    RoleName = dbUser.Role.Name,
                    ViewsUsed = used,
                    ViewsLimit = dbUser.Role.ContentViewLimit
                };
            }
        }
    }
}