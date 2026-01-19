using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarieModele.Models
{
    public class Content
    {
        [Key]
        public int Id { get; set; }

        public int AuthorId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        public string Body { get; set; }

        public int ViewCount { get; set; }

        [MaxLength(20)]
        public string AccessLevel { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsPublished { get; set; }

        // Navigation
        [ForeignKey("AuthorId")]
        public virtual User Author { get; set; }

        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<ContentRating> Ratings { get; set; }
        public virtual ICollection<ContentView> Views { get; set; }
        public virtual ICollection<ContentTag> ContentTags { get; set; }
    }
}