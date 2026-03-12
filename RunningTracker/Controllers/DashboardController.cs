using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RunningTracker.Data;
using RunningTracker.Models;
using System.Security.Claims;

namespace RunningTracker.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var runs = _context.Runs
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RunDate)
                .ToList();

            // RUNNING STREAK

            var runDates = runs
                .Select(r => r.RunDate.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToList();

            int streak = 0;
            DateTime checkDay = DateTime.UtcNow.Date;

            while (runDates.Contains(checkDay))
            {
                streak++;
                checkDay = checkDay.AddDays(-1);
            }

            ViewBag.Streak = streak;

            // OVERALL STATS
            ViewBag.TotalRuns = runs.Count;
            ViewBag.TotalDistance = Math.Round(runs.Sum(r => r.Distance), 2);
            ViewBag.LongestRun = runs.Count > 0 ? runs.Max(r => r.Distance) : 0;
            ViewBag.FastestPace = runs.Count > 0 ? runs.Min(r => r.Pace) : 0;

            var now = DateTime.UtcNow;

            // WEEK
            var weekRuns = runs.Where(r => r.RunDate >= now.AddDays(-7)).ToList();

            ViewBag.WeekDistance = Math.Round(weekRuns.Sum(r => r.Distance), 2);
            ViewBag.WeekRuns = weekRuns.Count;
            ViewBag.WeekTime = weekRuns.Sum(r => r.Duration);
            ViewBag.WeekAvgPace = weekRuns.Count > 0 ? weekRuns.Average(r => r.Pace) : 0;

            // MONTH
            var monthRuns = runs.Where(r => r.RunDate >= now.AddMonths(-1)).ToList();

            ViewBag.MonthDistance = Math.Round(monthRuns.Sum(r => r.Distance), 2);
            ViewBag.MonthRuns = monthRuns.Count;
            ViewBag.MonthTime = monthRuns.Sum(r => r.Duration);
            ViewBag.MonthAvgPace = monthRuns.Count > 0 ? monthRuns.Average(r => r.Pace) : 0;

            // YEAR
            var yearRuns = runs.Where(r => r.RunDate >= now.AddYears(-1)).ToList();

            ViewBag.YearDistance = Math.Round(yearRuns.Sum(r => r.Distance), 2);
            ViewBag.YearRuns = yearRuns.Count;
            ViewBag.YearTime = yearRuns.Sum(r => r.Duration);
            ViewBag.YearAvgPace = yearRuns.Count > 0 ? yearRuns.Average(r => r.Pace) : 0;

            // RECENT RUNS
            ViewBag.RecentRuns = runs.Take(3).ToList();

            // WEEKLY GOAL
            var goal = _context.WeeklyGoals.FirstOrDefault(g => g.UserId == userId);
            ViewBag.WeeklyGoal = goal;

            // CURRENT WEEK DISTANCE
            var weekDistance = weekRuns.Sum(r => r.Distance);
            ViewBag.WeekDistanceProgress = Math.Round(weekDistance, 2);

            // ACTIVITY SUMMARY (LAST 7 DAYS)
            ViewBag.Last7Runs = weekRuns.Count;
            ViewBag.Last7Distance = Math.Round(weekRuns.Sum(r => r.Distance), 2);
            ViewBag.Last7Time = weekRuns.Sum(r => r.Duration);
            ViewBag.Last7AvgPace = weekRuns.Count > 0 ? weekRuns.Average(r => r.Pace) : 0;

            // Plan
            var plan = _context.RunningPlans.FirstOrDefault(p => p.UserId == userId);

            ViewBag.Plan = plan;
            ViewBag.Today = DateTime.Today.DayOfWeek.ToString();

            // HEATMAP DATA (LAST 12 WEEKS)

            var startDate = DateTime.UtcNow.Date.AddDays(-83);

            var heatmap = runs
                .Where(r => r.RunDate >= startDate)
                .GroupBy(r => r.RunDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Distance = g.Sum(x => x.Distance),
                    HasRace = g.Any(x => x.RunType == "Race")
                })
                .ToList();

            ViewBag.Heatmap = heatmap;

            return View();
        }


    }
}