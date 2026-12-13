using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Controllers
{
    public class TrainersController : Controller
    {
        private readonly GymDbContext _context;

        public TrainersController(
            GymDbContext context)
        {
            _context = context;
        }

        // =========================
        // DANH SÁCH PT
        // =========================
        public async Task<IActionResult> Index()
        {
            return View(
                await _context.Trainers.ToListAsync());
        }

        // =========================
        // CREATE - GET
        // =========================
        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // CREATE - POST
        // =========================
        [HttpPost]
        public IActionResult Create(Trainer trainer,
                            string username,
                            string password)
        {
            if (ModelState.IsValid)
            {
                // Lưu PT
                _context.Trainers.Add(trainer);

                _context.SaveChanges();

                // Tạo tài khoản đăng nhập PT
                User user = new User
                {
                    FullName = trainer.FullName,
                    Username = username,
                    Password = password,
                    Role = "PT"
                };

                _context.Users.Add(user);

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }


            return View(trainer);
        }
    }
}