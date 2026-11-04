using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public interface IBlogPostService
    {
      
        Task<List<BlogPostResponse>> GetAllBlogPostsAsync();
        
        Task<BlogPostResponse?> GetBlogPostByIdAsync(int id);

        Task<BlogPostResponse> AddBlogPostAsync(CreateBlogPostRequest project);

        Task<bool> UpdateBlogPostAsync(int id, UpdateBlogPostRequest project);

        Task<bool> DeleteBlogPostAsync(int id);


    
    }
}
