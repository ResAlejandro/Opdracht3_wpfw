using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Data;
using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public class BlogPostService(AppDatabaseContext context) : IBlogPostService
    {

        public async Task<BlogPostResponse> AddBlogPostAsync(CreateBlogPostRequest blogPost)
        {
            var newBlogPost = new BlogPost
            {
                Title = blogPost.Title,
                Text = blogPost.Text,
                PublicationDate = blogPost.PublicationDate,
            };

            context.BlogPosts.Add(newBlogPost);
            await context.SaveChangesAsync();

            return new BlogPostResponse
            {
                Id = newBlogPost.Id,
                Title = blogPost.Title,
                Text = blogPost.Text,
                PublicationDate = blogPost.PublicationDate,
            };
        }

        public async Task<bool> DeleteBlogPostAsync(int id)
        {
            var existingBlogPost = await context.BlogPosts.FindAsync(id);
            if (existingBlogPost is null)
                return false;

            context.BlogPosts.Remove(existingBlogPost);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BlogPostResponse>> GetAllBlogPostsAsync()
           => await context.BlogPosts.Select(b => new BlogPostResponse
           {
               Id = b.Id,
               Title = b.Title,
               Text = b.Text,
               PublicationDate = b.PublicationDate,
           }).ToListAsync();





        public async Task<BlogPostResponse?> GetBlogPostByIdAsync(int id)
        {
            var result = await context.BlogPosts
                .Where(b => b.Id == id)
                .Select(b => new BlogPostResponse
                {
                    Id = b.Id,
                    Title = b.Title,
                    Text = b.Text,
                    PublicationDate = b.PublicationDate,
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> UpdateBlogPostAsync(int id, UpdateBlogPostRequest blogPost)
        {
            var existingBlogPost = await context.BlogPosts.FindAsync(id);
            if (existingBlogPost is null)
            return false;
            

            existingBlogPost.Title = blogPost.Title;
            existingBlogPost.Text = blogPost.Text;
            existingBlogPost.PublicationDate = blogPost.PublicationDate;
           

            await context.SaveChangesAsync();
            return true;
        }


    }
}