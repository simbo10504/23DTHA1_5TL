using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class CheckInController : Controller
    {
        private readonly GymDbContext _context;

        public CheckInController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /CheckIn
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            int memberId = !string.IsNullOrEmpty(memberIdStr) ? int.Parse(memberIdStr) : 0;

            if (role == "Member" && memberId > 0)
            {
                ViewBag.CurrentMember = await _context.Members
                    .Include(m => m.Package)
                    .FirstOrDefaultAsync(m => m.Id == memberId);

                ViewBag.RecentCheckIns = await _context.CheckIns
                    .Where(c => c.MemberId == memberId)
                    .OrderByDescending(c => c.CheckInTime)
                    .Take(5)
                    .ToListAsync();
            }
            else
            {
                ViewBag.Members = await _context.Members.ToListAsync();
                ViewBag.RecentCheckIns = await _context.CheckIns
                    .OrderByDescending(c => c.CheckInTime)
                    .Take(10)
                    .ToListAsync();
            }

            return View();
        }

        // POST: /CheckIn
        [HttpPost]
        public async Task<IActionResult> Index(int? memberId, string location)
        {
            var role = HttpContext.Session.GetString("Role");
            string selectedLocation = string.IsNullOrWhiteSpace(location) 
                ? "Cơ sở 1: 5TL Tower, Quận 1, TP. HCM" 
                : location.Trim();

            Member? member = null;

            if (role == "Member")
            {
                var memberIdStr = HttpContext.Session.GetString("MemberId");
                if (!string.IsNullOrEmpty(memberIdStr))
                {
                    int mId = int.Parse(memberIdStr);
                    member = await _context.Members.FindAsync(mId);
                }
            }

            if (member == null && memberId.HasValue)
            {
                member = await _context.Members.FindAsync(memberId.Value);
            }

            if (member == null)
            {
                // Fallback to first member if testing
                member = await _context.Members.FirstOrDefaultAsync();
            }

            if (member != null)
            {
                var checkIn = new CheckIn
                {
                    MemberId = member.Id,
                    MemberName = member.FullName,
                    CheckInTime = DateTime.Now,
                    Location = selectedLocation
                };

                _context.CheckIns.Add(checkIn);
                await _context.SaveChangesAsync();

                ViewBag.SuccessCheckIn = true;
                ViewBag.CheckInInfo = checkIn;
                TempData["Success"] = $"Check-in thành công tại {selectedLocation}!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /CheckIn/History
        public async Task<IActionResult> History()
        {
            var data = await _context.CheckIns
                .OrderByDescending(x => x.CheckInTime)
                .ToListAsync();

            return View(data);
        }
    }
}