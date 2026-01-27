using System;
using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models
{
    public class CommentViewModel
    {
        public int Id { get; set; }
        
        public int ContentId { get; set; }
        
        [Required]
        public string Text { get; set; }
        
        public string Username { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }
}