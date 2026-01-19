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

        public Content GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                return context.Contents.FirstOrDefault(c => c.Id == id);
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