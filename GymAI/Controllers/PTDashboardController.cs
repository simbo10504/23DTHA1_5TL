using GymAI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Controllers
{
    public class PTDashboardController : Controller
    {
        private readonly GymDbContext _context;

        public PTDashboardController(
            GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var trainerId =
                HttpContext.Session
                .GetString("TrainerId");

            if (trainerId == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            int id = int.Parse(trainerId);

            var members =
                _context.Members
                .Where(x => x.TrainerId == id)
                .ToList();

            ViewBag.TotalMembers =
                members.Count();

            return View(members);
        }
    }
}