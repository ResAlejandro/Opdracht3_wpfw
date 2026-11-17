using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Data
{
    public class AppDatabaseContext : IdentityDbContext<User>
    {
        public AppDatabaseContext(DbContextOptions<AppDatabaseContext> options) : base(options) { }
        public DbSet<Project> Projects { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }

    }
}
