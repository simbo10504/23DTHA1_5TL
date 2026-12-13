using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymAI.Controllers
{
    public class ManualCheckInController : Controller
    {
        private readonly GymDbContext _context;

        public ManualCheckInController(
            GymDbContext context)
        {
            _context = context;
        }

        // =========================
        // DANH SÁCH CHECK-IN
        // =========================
        public IActionResult Index()
        {
            var members = _context.Members.ToList();

            var checkedToday = _context.ManualCheckIns
                .Where(x => x.CheckInTime.Date == DateTime.Today)
                .Select(x => x.MemberName)
                .ToList();

            ViewBag.CheckedList = checkedToday;

            return View(members);
        }

        // =========================
        // CHECK-IN
        // =========================
        public IActionResult CheckIn(int id)
        {
            var member = _context.Members
                .FirstOrDefault(x => x.Id == id);

            if (member == null)
            {
                return NotFound();
            }

            // CHECK ĐÃ CHECK-IN HÔM NAY CHƯA
            var checkedToday = _context.ManualCheckIns
                .Any(x =>
                    x.MemberName == member.FullName &&
                    x.CheckInTime.Date == DateTime.Today);

            if (!checkedToday)
            {
                ManualCheckIn checkin =
     new ManualCheckIn()
     {
         MemberName = member.FullName,

         PackageName = member.Package?.Name ?? "",

         CheckInTime = DateTime.Now,

         Status = "Đã check-in"
     }; 

                _context.ManualCheckIns.Add(checkin);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}