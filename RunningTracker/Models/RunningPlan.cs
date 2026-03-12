using System.ComponentModel.DataAnnotations;

namespace RunningTracker.Models
{
    public class RunningPlan
    {
        [Key]
        public int PlanId { get; set; }

        public int UserId { get; set; }

        public string Monday { get; set; }
        public string? MondayNote { get; set; }

        public string Tuesday { get; set; }
        public string? TuesdayNote { get; set; }

        public string Wednesday { get; set; }
        public string? WednesdayNote { get; set; }

        public string Thursday { get; set; }
        public string? ThursdayNote { get; set; }

        public string Friday { get; set; }
        public string? FridayNote { get; set; }

        public string Saturday { get; set; }
        public string? SaturdayNote { get; set; }

        public string Sunday { get; set; }
        public string? SundayNote { get; set; }
    }
}