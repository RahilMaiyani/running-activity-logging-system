using System.ComponentModel.DataAnnotations;

namespace RunningTracker.Models
{
    public class WeeklyGoal
    {
        [Key]
        public int GoalId { get; set; }

        public int UserId { get; set; }

        public double DistanceGoal { get; set; }
    }
}