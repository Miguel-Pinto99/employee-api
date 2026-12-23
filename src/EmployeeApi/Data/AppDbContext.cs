using System.Collections.Generic;
using System.Data.Common;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeApi.Data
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
