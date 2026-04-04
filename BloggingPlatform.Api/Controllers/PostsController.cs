using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloggingPlatform.Api.Models;
using BloggingPlatform.Api.Data;
using BloggingPlatform.Api.DTOs;

namespace BloggingPlatform.Api.Controllers
{
    [ApiController]
    [Route("posts")]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PostsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts([FromQuery] string? term)
        {
            var query = _context.BlogPosts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var lowerTerm = term.ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(lowerTerm) ||
                    p.Content.ToLower().Contains(lowerTerm) ||
                    p.Category.ToLower().Contains(lowerTerm));
            }

            var posts = await query.ToListAsync();

            var postsDto = posts.Select(p => new BlogPostDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                Category = p.Category,
                Tags = p.Tags,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            }).ToList();

            return Ok(postsDto); // 200 OK
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);

            if (post == null)
            {
                return NotFound(); // 404 Not Found
            }

            var postDto = new BlogPostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Category = post.Category,
                Tags = post.Tags,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt
            };

            return Ok(postDto); // 200 OK
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CreateBlogPostDto newPostDto)
        {
            var blogPostEntity = new BlogPost
            {
                Title = newPostDto.Title,
                Content = newPostDto.Content,
                Category = newPostDto.Category,
                Tags = newPostDto.Tags,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.BlogPosts.Add(blogPostEntity);
            await _context.SaveChangesAsync();

            var responseDto = new BlogPostDto
            {
                Id = blogPostEntity.Id,
                Title = blogPostEntity.Title,
                Content = blogPostEntity.Content,
                Category = blogPostEntity.Category,
                Tags = blogPostEntity.Tags,
                CreatedAt = blogPostEntity.CreatedAt,
                UpdatedAt = blogPostEntity.UpdatedAt
            };

            return CreatedAtAction(nameof(GetPost), new { id = blogPostEntity.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] UpdateBlogPostDto updatedPostDto)
        {
            var existingPost = await _context.BlogPosts.FindAsync(id);

            if (existingPost == null)
            {
                return NotFound(); // 404 Not Found
            }

            existingPost.Title = updatedPostDto.Title;
            existingPost.Content = updatedPostDto.Content;
            existingPost.Category = updatedPostDto.Category;
            existingPost.Tags = updatedPostDto.Tags;
            existingPost.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var responseDto = new BlogPostDto
            {
                Id = existingPost.Id,
                Title = existingPost.Title,
                Content = existingPost.Content,
                Category = existingPost.Category,
                Tags = existingPost.Tags,
                CreatedAt = existingPost.CreatedAt,
                UpdatedAt = existingPost.UpdatedAt
            };

            return Ok(responseDto); // 200 OK
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var postToDelete = await _context.BlogPosts.FindAsync(id);

            if (postToDelete == null)
            {
                return NotFound(); // 404 Not Found
            }

            _context.BlogPosts.Remove(postToDelete);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }
    }
}