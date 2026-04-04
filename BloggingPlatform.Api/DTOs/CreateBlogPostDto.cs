using System.ComponentModel.DataAnnotations;

namespace BloggingPlatform.Api.DTOs
{
    public class CreateBlogPostDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public string Category { get; set; }

        public List<string> Tags { get; set; } = new List<string>();
    }
}