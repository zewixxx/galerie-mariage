using MariagePhotos.Models;
using Microsoft.EntityFrameworkCore;

namespace MariagePhotos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Photo> Photos { get; set; }
    }
}