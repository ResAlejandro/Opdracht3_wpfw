using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Data
{
    public class AppDatabaseContext(DbContextOptions<AppDatabaseContext> options) : DbContext (options)
    {
        public DbSet<Project> Projects => Set<Project>();

        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    }
}
