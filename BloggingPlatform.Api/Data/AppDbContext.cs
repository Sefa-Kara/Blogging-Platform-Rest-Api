using BloggingPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BloggingPlatform.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<BlogPost> BlogPosts { get; set; }
    }
}