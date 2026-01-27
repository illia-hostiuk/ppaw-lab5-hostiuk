using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class ContentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Body")]
        public string Body { get; set; }

        [Required]
        [Display(Name = "Access level")]
        public string AccessLevel { get; set; }

        [Display(Name = "Published")]
        public bool IsPublished { get; set; }
        
        public bool IsViewed { get; set; }
        
        public int ViewsUsed { get; set; }
        public int ViewsLimit { get; set; }
        public int ViewsLeft => ViewsLimit == 0 ? int.MaxValue : ViewsLimit - ViewsUsed;
    }
}
