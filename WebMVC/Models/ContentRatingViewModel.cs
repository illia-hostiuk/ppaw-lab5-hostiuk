using System;
using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class ContentRatingViewModel
    {
        public int Id { get; set; }
        
        [Range(1,5)]
        public int Rating { get; set; }
        
        public string Username { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }
}