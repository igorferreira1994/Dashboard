using Dashboard.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TodoTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoTask>().HasKey(x => x.Id);
            modelBuilder.Entity<TodoTask>().Property(x => x.Responsible).IsRequired().HasMaxLength(100);
        }
    }
}
