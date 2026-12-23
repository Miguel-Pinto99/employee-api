using System.Collections.Generic;
using System.Data.Common;
using employee_api.Models;
using Microsoft.EntityFrameworkCore;


namespace employee_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<WorkPattern> WorkPattern { get; set; }
        public DbSet<Absent> Absent { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkPattern>()
                .HasMany(s => s.Parts)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkPattern>()
                .HasOne(x => x.User)
                .WithMany(x => x.WorkPatterns)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }

    }
}
