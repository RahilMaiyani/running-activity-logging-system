using Microsoft.EntityFrameworkCore;
using RunningTracker.Models;

namespace RunningTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Run> Runs { get; set; }
        public DbSet<RunningPlan> RunningPlans { get; set; }
        public DbSet<WeeklyGoal> WeeklyGoals { get; set; }
    }
}