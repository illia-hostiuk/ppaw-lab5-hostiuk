using LibrarieModele.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace Repository_CodeFirst.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContentTag> ContentTags { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ContentRating> ContentRatings { get; set; }
        public DbSet<ContentView> ContentViews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Content > User (Author)
            modelBuilder.Entity<Content>()
                .HasRequired(c => c.Author)
                .WithMany(u => u.Contents)
                .HasForeignKey(c => c.AuthorId)
                .WillCascadeOnDelete(false);

            // Comment > User
            modelBuilder.Entity<Comment>()
                .HasRequired(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            // ContentView > User
            modelBuilder.Entity<ContentView>()
                .HasRequired(cv => cv.User)
                .WithMany(u => u.ContentViews)
                .HasForeignKey(cv => cv.UserId)
                .WillCascadeOnDelete(false);

            // Subscription > User
            modelBuilder.Entity<Subscription>()
                .HasRequired(s => s.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.UserId)
                .WillCascadeOnDelete(false);

            // ContentTag composite PK
            modelBuilder.Entity<ContentTag>()
                .HasKey(ct => new { ct.ContentId, ct.TagId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
