using System;
using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class UserViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }
        
        [Display(Name = "Role")]
        public string RoleName { get; set; }
        
        [Display(Name = "Registered")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }
    }
}