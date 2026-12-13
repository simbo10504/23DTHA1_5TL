using GymAI.Data;
using Microsoft.AspNetCore.Mvc;

namespace GymAI.Controllers
{
    public class PackageController : Controller
    {
        private readonly GymDbContext _context;

        public PackageController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var packages = _context.Packages.ToList();

            return View(packages);
        }
    }
}