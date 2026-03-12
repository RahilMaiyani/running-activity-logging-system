using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RunningTracker.Data;
using RunningTracker.Models;
using System.Security.Claims;

namespace RunningTracker.Controllers
{
    [Authorize]
    public class RunsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RunsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Run run)
        {
            run.Pace = Math.Round(run.Duration / run.Distance, 2);

            run.RunDate = DateTime.SpecifyKind(run.RunDate, DateTimeKind.Utc);

            var userId = int.Parse(User.FindFirst("UserId").Value);

            run.UserId = userId;
            if (string.IsNullOrEmpty(run.Notes))
            {
                run.Notes = "";
            }

            _context.Runs.Add(run);
            _context.SaveChanges();

            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Details(int id)
        {
            var run = _context.Runs.FirstOrDefault(r => r.RunId == id);

            if (run == null)
                return NotFound();

            return View(run);
        }

        public IActionResult Delete(int id)
        {
            var run = _context.Runs.FirstOrDefault(r => r.RunId == id);

            if (run == null)
                return NotFound();

            _context.Runs.Remove(run);
            _context.SaveChanges();

            return RedirectToAction("Index", "Dashboard");
        }
        public IActionResult All(DateTime? date, string distance, string sort, string type)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var runs = _context.Runs
                .Where(r => r.UserId == userId)
                .AsQueryable();

            if (date.HasValue)
            {
                var selectedDate = DateTime.SpecifyKind(date.Value, DateTimeKind.Utc);

                runs = runs.Where(r =>
                    r.RunDate.Date == selectedDate.Date);
            }

            if (!string.IsNullOrEmpty(distance))
            {
                var parts = distance.Split('-');

                double min = double.Parse(parts[0]);
                double max = double.Parse(parts[1]);

                runs = runs.Where(r =>
                    r.Distance >= min &&
                    r.Distance <= max);
            }

            if (!string.IsNullOrEmpty(type))
            {
                runs = runs.Where(r => r.RunType == type);
            }

            // SORTING
            if (sort == "oldest")
                runs = runs.OrderBy(r => r.RunDate);

            else if (sort == "distance")
                runs = runs.OrderByDescending(r => r.Distance);

            else if (sort == "pace")
                runs = runs.OrderBy(r => r.Pace);

            else
                runs = runs.OrderByDescending(r => r.RunDate);

            return View(runs.ToList());
        }

    }
}