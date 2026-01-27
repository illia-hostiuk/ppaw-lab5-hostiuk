using System;
using System.Collections.Generic;
using System.Linq;
using LibrarieModele.Models;
using Repository_CodeFirst.Data;

namespace Repository_CodeFirst
{
    public class ContentAccessor
    {
        public List<Content> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Contents.ToList();
            }
        }

        public Content GetByIdForUser(int contentId, int userId)
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users
                    .Include("Role")
                    .Include("ContentViews")
                    .FirstOrDefault(u => u.Id == userId);

                if (user == null)
                    throw new Exception("User not found");

                var content = context.Contents
                    .FirstOrDefault(c => c.Id == contentId && c.IsPublished);

                if (content == null)
                    return null;

                bool alreadyViewed = user.ContentViews
                    .Any(v => v.ContentId == contentId);

                bool isUnlimited = user.Role.ContentViewLimit == 0;

                if (!alreadyViewed && !isUnlimited)
                {
                    int uniqueViewsCount = user.ContentViews
                        .Select(v => v.ContentId)
                        .Distinct()
                        .Count();

                    if (uniqueViewsCount >= user.Role.ContentViewLimit)
                        throw new UnauthorizedAccessException("View limit exceeded");
                }

                if (!alreadyViewed)
                {
                    context.ContentViews.Add(new ContentView
                    {
                        UserId = userId,
                        ContentId = contentId,
                        ViewedAt = DateTime.Now
                    });

                    context.SaveChanges();
                }

                return content;
            }
        }

        public void Add(Content content)
        {
            using (var context = new AppDbContext())
            {
                content.CreatedAt = DateTime.Now;
                content.UpdatedAt = DateTime.Now;

                context.Contents.Add(content);
                context.SaveChanges();
            }
        }

        public void Update(Content content)
        {
            using (var context = new AppDbContext())
            {
                var existing = context.Contents.FirstOrDefault(c => c.Id == content.Id);
                if (existing == null) return;

                existing.Title = content.Title;
                existing.Body = content.Body;
                existing.AccessLevel = content.AccessLevel;
                existing.IsPublished = content.IsPublished;

                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var content = context.Contents.FirstOrDefault(c => c.Id == id);
                if (content == null) return;

                context.Contents.Remove(content);
                context.SaveChanges();
            }
        }
    }
}