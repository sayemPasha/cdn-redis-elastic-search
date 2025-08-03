using Microsoft.EntityFrameworkCore;
using ContentDeliveryApi.Models;

namespace ContentDeliveryApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Content> Content { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}