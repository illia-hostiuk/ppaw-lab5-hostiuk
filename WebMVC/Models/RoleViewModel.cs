using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class RoleViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Role")]
        public string Name { get; set; }
        
        [Display(Name = "View limit")]
        public int ContentViewLimit { get; set; }
    }
}