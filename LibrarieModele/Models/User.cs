using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarieModele.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        // Navigation
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }

        public virtual ICollection<Content> Contents { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<ContentRating> Ratings { get; set; }
        public virtual ICollection<ContentView> ContentViews { get; set; }
        public virtual ICollection<Subscription> Subscriptions { get; set; }
    }
}