using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RunningTracker.Data;
using RunningTracker.Models;
using System.Security.Claims;

namespace RunningTracker.Controllers
{
    [Authorize]
    public class GoalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoalController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var goal = _context.WeeklyGoals
                .FirstOrDefault(g => g.UserId == userId);

            if (goal == null)
            {
                goal = new WeeklyGoal();
            }

            return View(goal);
        }

        [HttpPost]
        public IActionResult Save(WeeklyGoal goal)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var existing = _context.WeeklyGoals
                .FirstOrDefault(g => g.UserId == userId);

            if (existing == null)
            {
                goal.UserId = userId;
                _context.WeeklyGoals.Add(goal);
            }
            else
            {
                existing.DistanceGoal = goal.DistanceGoal;
                _context.WeeklyGoals.Update(existing);
            }

            _context.SaveChanges();

            return RedirectToAction("Index", "Dashboard");
        }


        [HttpPost]
        public IActionResult Delete()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var goal = _context.WeeklyGoals
                .FirstOrDefault(g => g.UserId == userId);

            if (goal != null)
            {
                _context.WeeklyGoals.Remove(goal);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Dashboard");
        }

    }
}