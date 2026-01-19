using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarieModele.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        public int ContentId { get; set; }
        public int UserId { get; set; }

        public string Text { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsVisible { get; set; }

        // Navigation
        [ForeignKey("ContentId")]
        public virtual Content Content { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
