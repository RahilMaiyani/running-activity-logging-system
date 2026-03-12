using System.ComponentModel.DataAnnotations;

namespace RunningTracker.Models
{
    public class Run
    {
        [Key]
        public int RunId { get; set; }

        public int UserId { get; set; }

        public double Distance { get; set; }

        public double Duration { get; set; }

        public double Pace { get; set; }

        public string RunType { get; set; }

        public DateTime RunDate { get; set; } = DateTime.UtcNow;

        public string? Notes { get; set; }
    }
}