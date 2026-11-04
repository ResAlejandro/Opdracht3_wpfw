using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Services;
using System.Formats.Asn1;

namespace Opdracht3_wpfw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostController(IBlogPostService service) : ControllerBase
    {
        // Alle blogPosten ophalen
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<BlogPostResponse>>> GetBlogPosts()
            => Ok(await service.GetAllBlogPostsAsync());

        

        // 1 blogPost ophalen op basis van id
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<BlogPostResponse>> GetBlogPost(int id)
        {
            var blogPosts = await service.GetBlogPostByIdAsync(id);
            if (blogPosts is null)
            {
                return NotFound("BlogPost met de bijhorende id is niet gevonden");
            }
            return Ok(blogPosts);
        }

        //BlogPost aanmaken
        [HttpPost("Add")]
        public async Task<ActionResult<BlogPostResponse>> AddBlogPost(CreateBlogPostRequest blogPost)
        {
            var createdBlogPost = await service.AddBlogPostAsync(blogPost);
            return CreatedAtAction(nameof(GetBlogPost), new { id = createdBlogPost.Id }, createdBlogPost);
        }

        //Een blogPost updaten
        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateBlogPost(int id, UpdateBlogPostRequest blogPost)
        {
            var updated = await service.UpdateBlogPostAsync(id, blogPost);
            return updated ? NoContent() : NotFound("BlogPost met de bijhorende id is niet gevonden");
        }

        //Een blogPost verwijderen
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteBlogPost(int id)
        {
            var deleted = await service.DeleteBlogPostAsync(id);
            return deleted ? NoContent() : NotFound("BlogPost met de bijhorende id is niet gevonden");
        }



    }
}
