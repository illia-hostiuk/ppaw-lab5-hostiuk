using System;

namespace WebMVC.Models
{
    public class ContentViewLogViewModel
    {
        public int Id { get; set; }
        
        public string Username { get; set; }
        
        public DateTime ViewedAt { get; set; }
    }
}