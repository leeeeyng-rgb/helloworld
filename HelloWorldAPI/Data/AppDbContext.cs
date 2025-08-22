using Microsoft.EntityFrameworkCore;
using HelloWorldAPI.Models;

namespace HelloWorldAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Candidate> Candidate { get; set; }
    }
}
