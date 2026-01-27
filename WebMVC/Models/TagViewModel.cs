using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class TagViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
    }
}