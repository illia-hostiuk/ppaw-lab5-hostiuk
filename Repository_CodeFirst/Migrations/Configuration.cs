namespace Repository_CodeFirst.Migrations
{
    using LibrarieModele.Models;
    using Repository_CodeFirst.Data;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Repository_CodeFirst.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(AppDbContext context)
        {
            var reader = new Role { Name = "READER", ContentViewLimit = 3 };
            var creator = new Role { Name = "CREATOR", ContentViewLimit = 10 };

            context.Roles.AddOrUpdate(r => r.Name, reader, creator);
            context.SaveChanges();

            var user1 = new User
            {
                Username = "reader1",
                Email = "reader@test.com",
                PasswordHash = "hash",
                RoleId = reader.Id,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            var user2 = new User
            {
                Username = "creator1",
                Email = "creator@test.com",
                PasswordHash = "hash",
                RoleId = creator.Id,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            context.Users.AddOrUpdate(u => u.Username, user1, user2);
            context.SaveChanges();

            var content = new Content
            {
                Title = "First Article",
                Body = "Code First test content",
                AuthorId = user2.Id,
                CreatedAt = DateTime.Now,
                IsPublished = true
            };

            context.Contents.AddOrUpdate(c => c.Title, content);
            context.SaveChanges();
        }
    }
}
