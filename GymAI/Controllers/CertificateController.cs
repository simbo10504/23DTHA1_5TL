using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class CertificateController : Controller
    {
        private readonly GymDbContext _context;

        public CertificateController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /Certificate
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role") ?? "Member";
            var query = _context.Certificates.Include(x => x.Member).AsQueryable();

            if (role == "Member")
            {
                var memberIdStr = HttpContext.Session.GetString("MemberId");
                int memberId = !string.IsNullOrEmpty(memberIdStr) ? int.Parse(memberIdStr) : 0;
                
                // Hội viên CHỈ xem được chứng nhận đã được Admin DUYỆT
                query = query.Where(c => c.MemberId == memberId && c.Status == "Đã duyệt");
            }
            else if (role == "PT")
            {
                var trainerIdStr = HttpContext.Session.GetString("TrainerId");
                int trainerId = !string.IsNullOrEmpty(trainerIdStr) ? int.Parse(trainerIdStr) : 0;
                
                // PT xem chứng nhận của các học viên do mình phụ trách
                var myMemberIds = _context.Members.Where(m => m.TrainerId == trainerId).Select(m => m.Id).ToList();
                query = query.Where(c => myMemberIds.Contains(c.MemberId) || c.SubmittedBy == HttpContext.Session.GetString("FullName"));
            }

            var certificates = await query.OrderByDescending(c => c.IssueDate).ToListAsync();
            ViewBag.UserRole = role;
            return View(certificates);
        }

        // GET: /Certificate/Create (Dành cho PT cấp chứng nhận cho học viên)
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("Role");
            var trainerIdStr = HttpContext.Session.GetString("TrainerId");
            int trainerId = !string.IsNullOrEmpty(trainerIdStr) ? int.Parse(trainerIdStr) : 0;

            // Nếu PT tạo: chỉ hiển thị học viên của PT đó; nếu Admin tạo: hiển thị tất cả
            var membersQuery = _context.Members.AsQueryable();
            if (role == "PT" && trainerId > 0)
            {
                membersQuery = membersQuery.Where(m => m.TrainerId == trainerId);
            }

            ViewBag.MemberId = new SelectList(membersQuery.ToList(), "Id", "FullName");
            return View();
        }

        // POST: /Certificate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Certificate certificate)
        {
            if (ModelState.IsValid)
            {
                certificate.IssueDate = DateTime.Now;
                certificate.CertificateCode = "5TL-CERT-" + DateTime.Now.ToString("yyyyMM") + "-" + new Random().Next(1000, 9999);
                
                // Mặc định chứng nhận do PT nộp sẽ ở trạng thái Chờ duyệt
                certificate.Status = "Chờ duyệt";
                certificate.SubmittedBy = HttpContext.Session.GetString("FullName") ?? "HLV PT";

                _context.Certificates.Add(certificate);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã gửi thông tin chứng nhận! Yêu cầu đã được chuyển tới Quản trị viên (Admin) để xác nhận.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MemberId = new SelectList(_context.Members.ToList(), "Id", "FullName", certificate.MemberId);
            return View(certificate);
        }

        // POST: /Certificate/Approve/5 (Chỉ Admin có quyền duyệt)
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return Unauthorized();
            }

            var cert = await _context.Certificates.FindAsync(id);
            if (cert != null)
            {
                cert.Status = "Đã duyệt";
                cert.ApprovedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Admin đã phê duyệt thành công chứng nhận mã {cert.CertificateCode}!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Certificate/Reject/5 (Admin từ chối)
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return Unauthorized();
            }

            var cert = await _context.Certificates.FindAsync(id);
            if (cert != null)
            {
                cert.Status = "Từ chối";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã từ chối chứng nhận {cert.CertificateCode}!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Certificate/Details/5 (Xem văn bằng chính thức)
        public async Task<IActionResult> Details(int id)
        {
            var cert = await _context.Certificates
                .Include(x => x.Member)
                    .ThenInclude(m => m.Trainer)
                .Include(x => x.Member)
                    .ThenInclude(m => m.Package)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (cert == null) return NotFound();

            var role = HttpContext.Session.GetString("Role");
            // Nếu là Member và chứng nhận chưa được duyệt thì không được xem
            if (role == "Member" && cert.Status != "Đã duyệt")
            {
                TempData["Error"] = "Chứng nhận này đang chờ Quản trị viên phê duyệt.";
                return RedirectToAction(nameof(Index));
            }

            return View(cert);
        }
    }
}