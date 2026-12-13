using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly GymDbContext _context;

        public HomeController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Lay danh sach goi tap
            ViewBag.Packages = _context.Packages.ToList();

            // Lay danh sach HLV
            ViewBag.Trainers = _context.Trainers.ToList();

            // Tong hoi vien
            ViewBag.TotalMembers = _context.Members.Count();

            return View();
        }

        public IActionResult Dashboard()
        {
            ViewBag.MemberCount = _context.Members.Count();
            ViewBag.TrainerCount = _context.Trainers.Count();
            ViewBag.InvoiceCount = _context.Invoices.Count();
            ViewBag.Revenue = _context.Payments.Sum(x => x.Amount);
            return View();
        }
    }
}