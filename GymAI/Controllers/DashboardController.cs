using GymAI.Data;
using Microsoft.AspNetCore.Mvc;

namespace GymAI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly GymDbContext _context;

        public DashboardController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.MemberCount =
                _context.Members.Count();

            ViewBag.TrainerCount =
                _context.Trainers.Count();

            ViewBag.PaymentCount =
                _context.Payments.Count();

            ViewBag.TotalRevenue =
                _context.Payments.Sum(x => x.Amount);

            return View();
        }
    }
}