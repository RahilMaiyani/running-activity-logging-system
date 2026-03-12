using Microsoft.AspNetCore.Mvc;
using RunningTracker.Data;
using RunningTracker.Models;
using System.Security.Claims;

namespace RunningTracker.Controllers
{
    public class PlanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlanController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int userId = int.Parse(User.FindFirst("UserId").Value);

            var plan = _context.RunningPlans
                .FirstOrDefault(p => p.UserId == userId);

            if (plan == null)
            {
                plan = new RunningPlan();
            }

            return View(plan);
        }

        [HttpPost]
        public IActionResult Save(RunningPlan plan)
        {
            int userId = int.Parse(User.FindFirst("UserId").Value);

            var existing = _context.RunningPlans
                .FirstOrDefault(p => p.UserId == userId);

            if (existing == null)
            {
                plan.UserId = userId;
                _context.RunningPlans.Add(plan);
            }
            else
            {
                existing.Monday = plan.Monday;
                existing.MondayNote = plan.MondayNote;

                existing.Tuesday = plan.Tuesday;
                existing.TuesdayNote = plan.TuesdayNote;

                existing.Wednesday = plan.Wednesday;
                existing.WednesdayNote = plan.WednesdayNote;

                existing.Thursday = plan.Thursday;
                existing.ThursdayNote = plan.ThursdayNote;

                existing.Friday = plan.Friday;
                existing.FridayNote = plan.FridayNote;

                existing.Saturday = plan.Saturday;
                existing.SaturdayNote = plan.SaturdayNote;

                existing.Sunday = plan.Sunday;
                existing.SundayNote = plan.SundayNote;
            }

            _context.SaveChanges();
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult Delete()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var plan = _context.RunningPlans
                .FirstOrDefault(p => p.UserId == userId);

            if (plan != null)
            {
                _context.RunningPlans.Remove(plan);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Dashboard");
        }

    }
}