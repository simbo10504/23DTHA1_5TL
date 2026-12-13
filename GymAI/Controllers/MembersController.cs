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
    public class MemberController : Controller
    {
        private readonly GymDbContext _context;

        public MemberController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /Member
        public async Task<IActionResult> Index()
        {
            var members = await _context.Members
                .Include(m => m.Package)
                .Include(m => m.Trainer)
                .ToListAsync();

            return View(members);
        }

        public IActionResult Profile()
        {
            return RedirectToAction("Index", "Profile");
        }

        // GET: /Member/Create
        public IActionResult Create()
        {
            ViewData["PackageId"] = new SelectList(_context.Packages, "Id", "Name");
            ViewData["TrainerId"] = new SelectList(_context.Trainers, "Id", "FullName");
            return View();
        }

        // POST: /Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member, string? username, string? password)
        {
            if (ModelState.IsValid)
            {
                if (member.RegisterDate == default)
                {
                    member.RegisterDate = DateTime.Now;
                }
                if (member.ExpiredDate == default)
                {
                    member.ExpiredDate = DateTime.Now.AddYears(1);
                }
                member.PackageStatus = "Active";

                _context.Members.Add(member);
                await _context.SaveChangesAsync();

                // TỰ ĐỘNG TẠO TÀI KHOẢN ĐĂNG NHẬP CHO HỘI VIÊN MỚI
                string loginUser = !string.IsNullOrWhiteSpace(username) ? username.Trim() : (!string.IsNullOrWhiteSpace(member.Phone) ? member.Phone.Trim() : "member" + member.Id);
                string loginPass = !string.IsNullOrWhiteSpace(password) ? password.Trim() : "123";

                if (!_context.Users.Any(u => u.Username == loginUser))
                {
                    var user = new User
                    {
                        FullName = member.FullName,
                        Username = loginUser,
                        Password = loginPass,
                        Role = "Member"
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = $"Đã tạo hội viên và tài khoản '{loginUser}' thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["PackageId"] = new SelectList(_context.Packages, "Id", "Name", member.PackageId);
            ViewData["TrainerId"] = new SelectList(_context.Trainers, "Id", "FullName", member.TrainerId);
            return View(member);
        }

        // GET: /Member/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            ViewData["PackageId"] = new SelectList(_context.Packages, "Id", "Name", member.PackageId);
            ViewData["TrainerId"] = new SelectList(_context.Trainers, "Id", "FullName", member.TrainerId);
            return View(member);
        }

        // POST: /Member/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member member)
        {
            if (id != member.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(member);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã cập nhật thông tin hội viên thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Members.Any(e => e.Id == member.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PackageId"] = new SelectList(_context.Packages, "Id", "Name", member.PackageId);
            ViewData["TrainerId"] = new SelectList(_context.Trainers, "Id", "FullName", member.TrainerId);
            return View(member);
        }

        // POST: /Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member != null)
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa hội viên thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}