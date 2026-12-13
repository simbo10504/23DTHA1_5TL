using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class ProfileController : Controller
    {
        private readonly GymDbContext _context;

        public ProfileController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /Profile
        public async Task<IActionResult> Index()
        {
            string? memberIdString = HttpContext.Session.GetString("MemberId");

            if (string.IsNullOrEmpty(memberIdString))
            {
                // Thử tìm theo username/fullname nếu session chưa có MemberId
                var username = HttpContext.Session.GetString("User");
                var user = _context.Users.FirstOrDefault(u => u.Username == username);
                var m = _context.Members.FirstOrDefault(x => x.FullName == (user != null ? user.FullName : username));
                if (m != null)
                {
                    memberIdString = m.Id.ToString();
                    HttpContext.Session.SetString("MemberId", memberIdString);
                }
                else
                {
                    // Fallback to first member
                    var fallbackMember = _context.Members.FirstOrDefault();
                    if (fallbackMember != null)
                    {
                        memberIdString = fallbackMember.Id.ToString();
                        HttpContext.Session.SetString("MemberId", memberIdString);
                    }
                    else
                    {
                        return RedirectToAction("Login", "Account");
                    }
                }
            }

            int memberId = Convert.ToInt32(memberIdString);

            var member = await _context.Members
                .Include(x => x.Package)
                .Include(x => x.Trainer)
                .FirstOrDefaultAsync(x => x.Id == memberId);

            if (member == null) return RedirectToAction("Login", "Account");

            ViewBag.CheckIns = await _context.CheckIns
                .Where(x => x.MemberId == memberId)
                .OrderByDescending(x => x.CheckInTime)
                .Take(20)
                .ToListAsync();

            ViewBag.Assessments = await _context.Assessments
                .Where(x => x.MemberId == memberId)
                .OrderByDescending(x => x.AssessmentDate)
                .ToListAsync();

            // CHỈ LẤY CHỨNG NHẬN ĐÃ ĐƯỢC ADMIN DUYỆT
            ViewBag.Certificates = await _context.Certificates
                .Where(x => x.MemberId == memberId && x.Status == "Đã duyệt")
                .ToListAsync();

            // Chứng nhận đang chờ duyệt
            ViewBag.PendingCertCount = await _context.Certificates
                .CountAsync(x => x.MemberId == memberId && x.Status != "Đã duyệt");

            return View(member);
        }

        // POST: /Profile/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string fullName, string phone, string email, DateTime? birthDate, double height, double weight)
        {
            string? memberIdString = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberIdString)) return RedirectToAction("Login", "Account");

            int memberId = Convert.ToInt32(memberIdString);
            var member = await _context.Members.FindAsync(memberId);

            if (member != null)
            {
                member.FullName = fullName;
                member.Phone = phone;
                member.Email = email;
                member.BirthDate = birthDate;
                member.Height = height;
                member.Weight = weight;

                // Cập nhật tên vào User session và bảng Users
                HttpContext.Session.SetString("FullName", fullName);
                var username = HttpContext.Session.GetString("User");
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
                if (user != null)
                {
                    user.FullName = fullName;
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật và lưu thông tin hồ sơ thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}