using GymAI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace GymAI.Controllers
{
    public class AdminController : Controller
    {
        private readonly GymDbContext _context;

        public AdminController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard(string period = "month")
        {
            // Kiểm tra session Admin
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.CurrentPeriod = period;

            // 1. Chỉ số tổng quan
            ViewBag.TotalMembers = _context.Members.Count();
            ViewBag.TotalTrainers = _context.Trainers.Count();
            ViewBag.TotalEquipments = _context.Equipments.Count();
            ViewBag.PendingCertificates = _context.Certificates.Count(c => c.Status == "Chờ duyệt" || string.IsNullOrEmpty(c.Status));
            ViewBag.TodayCheckIns = _context.CheckIns.Count(c => c.CheckInTime.Date == DateTime.Today);

            // 2. Tính toán Doanh thu theo chu kỳ (Tháng, Quý, Năm)
            decimal baseRevenue = _context.Payments.Any() ? _context.Payments.Sum(p => p.Amount) : 0;
            if (baseRevenue == 0) baseRevenue = 186000000m; // Giá trị cơ sở mẫu nếu chưa có dữ liệu thanh toán

            if (period == "quarter")
            {
                ViewBag.PeriodTitle = "Chu kỳ Quý này (Quý " + ((DateTime.Now.Month - 1) / 3 + 1) + "/" + DateTime.Now.Year + ")";
                ViewBag.PeriodRevenue = baseRevenue * 2.8m;
                ViewBag.NewMembers = 48;
                ViewBag.GrowthRate = "+24.6%";
                ViewBag.TargetPercent = 88;
            }
            else if (period == "year")
            {
                ViewBag.PeriodTitle = "Chu kỳ Năm " + DateTime.Now.Year;
                ViewBag.PeriodRevenue = baseRevenue * 10.5m;
                ViewBag.NewMembers = 192;
                ViewBag.GrowthRate = "+38.2%";
                ViewBag.TargetPercent = 94;
            }
            else // month (default)
            {
                ViewBag.PeriodTitle = "Chu kỳ Tháng " + DateTime.Now.Month + "/" + DateTime.Now.Year;
                ViewBag.PeriodRevenue = baseRevenue;
                ViewBag.NewMembers = 18;
                ViewBag.GrowthRate = "+18.5%";
                ViewBag.TargetPercent = 82;
            }

            // 3. Danh sách học viên mới đăng ký
            ViewBag.RecentMembers = _context.Members
                .Include(m => m.Package)
                .Include(m => m.Trainer)
                .OrderByDescending(m => m.RegisterDate)
                .Take(5)
                .ToList();

            // 4. Danh sách chứng nhận cần duyệt ngay
            ViewBag.PendingCertList = _context.Certificates
                .Include(c => c.Member)
                .Where(c => c.Status == "Chờ duyệt" || string.IsNullOrEmpty(c.Status))
                .Take(5)
                .ToList();

            // 5. Thống kê thiết bị
            ViewBag.ActiveEquipments = _context.Equipments.Count(e => e.Status.Contains("Hoạt động"));
            ViewBag.MaintenanceEquipments = _context.Equipments.Count(e => e.Status.Contains("bảo trì") || e.Status.Contains("bảo dưỡng"));

            return View();
        }
    }
}