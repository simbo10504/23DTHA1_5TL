using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace GymAI.Controllers
{
    public class AccountController : Controller
    {
        private readonly GymDbContext _context;

        public AccountController(GymDbContext context)
        {
            _context = context;
        }

        // =========================
        // REGISTER - GET
        // =========================
        public IActionResult Register()
        {
            return View();
        }

        // =========================
        // REGISTER - POST
        // =========================
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);

                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }
        // =========================
        // SEED DỮ LIỆU TÀI KHOẢN DEMO
        // =========================
        private void SeedDemoAccounts()
        {
            try
            {
                // 1. Đảm bảo có ít nhất 1 Gói tập
                var package = _context.Packages.FirstOrDefault();
                if (package == null)
                {
                    package = new Package
                    {
                        Name = "Smart AI VIP (12 Tháng)",
                        DurationMonth = 12,
                        Price = 7200000m,
                        Promotion = "Giảm 40% + Tặng 3 Buổi PT AI Vision"
                    };
                    _context.Packages.Add(package);
                    _context.SaveChanges();
                }

                // 2. Đảm bảo có Huấn luyện viên PT demo
                var trainer = _context.Trainers.FirstOrDefault();
                if (trainer == null)
                {
                    trainer = new Trainer
                    {
                        FullName = "Alex Trần",
                        Phone = "0901234567",
                        Specialty = "AI Vision, Sửa Form & Sức Bền",
                        Experience = "5 năm kinh nghiệm",
                        PTPackage = "Gói 1:1 Smart AI",
                        Price = 500000m
                    };
                    _context.Trainers.Add(trainer);
                    _context.SaveChanges();
                }

                // 3. Đảm bảo có Hội viên demo
                var member = _context.Members.FirstOrDefault();
                if (member == null)
                {
                    member = new Member
                    {
                        FullName = "Nguyễn Văn Nam",
                        Phone = "0987654321",
                        Email = "nam.nguyen@5TLgym.vn",
                        PackageId = package.Id,
                        TrainerId = trainer.Id,
                        Weight = 68.5,
                        Height = 175,
                        RegisterDate = DateTime.Now.AddMonths(-1),
                        ExpiredDate = DateTime.Now.AddMonths(11),
                        PackageStatus = "Active"
                    };
                    _context.Members.Add(member);
                    _context.SaveChanges();

                    // Thêm mẫu Check-In
                    if (!_context.CheckIns.Any(c => c.MemberId == member.Id))
                    {
                        _context.CheckIns.Add(new CheckIn
                        {
                            MemberId = member.Id,
                            MemberName = member.FullName,
                            CheckInTime = DateTime.Now.AddHours(-3)
                        });
                    }

                    // Thêm mẫu Assessment InBody
                    if (!_context.Assessments.Any(a => a.MemberId == member.Id))
                    {
                        _context.Assessments.Add(new Assessment
                        {
                            MemberId = member.Id,
                            AssessmentDate = DateTime.Now.AddDays(-5),
                            Height = 175,
                            Weight = 68.5,
                            MuscleMass = 33.5,
                            BodyFat = 14.5,
                            BMI = 22.4,
                            Score = 92,
                            Result = "Xuất sắc (AI Chuẩn form)",
                            Note = "Chỉ số cơ xương nạc phát triển vượt bậc. Form squat đạt 99% theo camera AI."
                        });
                    }

                    _context.SaveChanges();
                }

                // 4. TÀI KHOẢN DEMO 1: ADMIN (admin / 123)
                var adminUser = _context.Users.FirstOrDefault(x => x.Username == "admin");
                if (adminUser == null)
                {
                    _context.Users.Add(new User
                    {
                        FullName = "Quản trị viên 5TL Gym",
                        Username = "admin",
                        Password = "123",
                        Role = "Admin"
                    });
                }
                else
                {
                    adminUser.Password = "123";
                    adminUser.Role = "Admin";
                }

                // 5. TÀI KHOẢN DEMO 2: PT (pt / 123)
                var ptUser = _context.Users.FirstOrDefault(x => x.Username == "pt");
                if (ptUser == null)
                {
                    _context.Users.Add(new User
                    {
                        FullName = trainer.FullName,
                        Username = "pt",
                        Password = "123",
                        Role = "PT",
                        TrainerId = trainer.Id
                    });
                }
                else
                {
                    ptUser.Password = "123";
                    ptUser.Role = "PT";
                    ptUser.TrainerId = trainer.Id;
                }

                // 6. TÀI KHOẢN DEMO 3: HỘI VIÊN (hoivien / 123 hoặc member / 123)
                var memberUser = _context.Users.FirstOrDefault(x => x.Username == "hoivien");
                if (memberUser == null)
                {
                    _context.Users.Add(new User
                    {
                        FullName = member.FullName,
                        Username = "hoivien",
                        Password = "123",
                        Role = "Member"
                    });
                }
                else
                {
                    memberUser.Password = "123";
                    memberUser.Role = "Member";
                }

                _context.SaveChanges();
            }
            catch
            {
                // Bỏ qua lỗi nếu database tạm thời bận
            }
        }

        // =========================
        // LOGIN - GET
        // =========================
        public IActionResult Login()
        {
            SeedDemoAccounts();

            return View();
        }

        // =========================
        // LOGIN - POST
        // =========================
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            SeedDemoAccounts();

            var user = _context.Users.FirstOrDefault(x =>
                x.Username == username &&
                x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            HttpContext.Session.SetString("User", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("FullName", user.FullName);

            // 1. Phân quyền Admin
            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            // 2. Phân quyền Huấn luyện viên PT
            if (user.Role == "PT")
            {
                int trainerId = user.TrainerId 
                    ?? _context.Trainers.FirstOrDefault(t => t.FullName == user.FullName)?.Id 
                    ?? _context.Trainers.FirstOrDefault()?.Id 
                    ?? 1;

                HttpContext.Session.SetString("TrainerId", trainerId.ToString());
                return RedirectToAction("Index", "PTDashboard");
            }

            // 3. Phân quyền Hội viên (Member)
            var member = _context.Members.FirstOrDefault(m => m.FullName == user.FullName || m.Email.Contains(user.Username))
                         ?? _context.Members.FirstOrDefault();

            if (member != null)
            {
                HttpContext.Session.SetString("MemberId", member.Id.ToString());
            }

            return RedirectToAction("Index", "Profile");
        }

        // =========================
        // LOGOUT
        // =========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

    }
}