using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class PTController : Controller
    {
        private readonly GymDbContext _context;

        public PTController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /PT
        public async Task<IActionResult> Index()
        {
            var trainerIdStr = HttpContext.Session.GetString("TrainerId");
            int trainerId = !string.IsNullOrEmpty(trainerIdStr) ? int.Parse(trainerIdStr) : 0;

            var members = await _context.Members
                .Include(x => x.Package)
                .Include(x => x.Trainer)
                .Where(x => x.TrainerId == trainerId || trainerId == 0)
                .ToListAsync();

            ViewBag.TrainerName = HttpContext.Session.GetString("FullName") ?? "HLV PT";
            return View(members);
        }

        // POST: /PT/UpdateTrainingPlan
        [HttpPost]
        public async Task<IActionResult> UpdateTrainingPlan(int memberId, string trainingPlan)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member != null)
            {
                member.TrainingPlan = trainingPlan;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật sơ đồ đào tạo cho học viên {member.FullName}!";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /PT/MemberDetails/5
        public async Task<IActionResult> MemberDetails(int id)
        {
            var member = await _context.Members
                .Include(x => x.Package)
                .Include(x => x.Trainer)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (member == null) return NotFound();

            ViewBag.CheckIns = await _context.CheckIns
                .Where(x => x.MemberId == id)
                .OrderByDescending(x => x.CheckInTime)
                .Take(20)
                .ToListAsync();

            ViewBag.Assessments = await _context.Assessments
                .Where(x => x.MemberId == id)
                .OrderByDescending(x => x.AssessmentDate)
                .ToListAsync();

            ViewBag.Certificates = await _context.Certificates
                .Where(x => x.MemberId == id)
                .OrderByDescending(x => x.IssueDate)
                .ToListAsync();

            return View(member);
        }
    }
}