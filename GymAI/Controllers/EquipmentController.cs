using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly GymDbContext _context;

        public EquipmentController(GymDbContext context)
        {
            _context = context;
        }

        // GET: /Equipment
        public async Task<IActionResult> Index()
        {
            var equipments = await _context.Equipments.ToListAsync();
            return View(equipments);
        }

        // POST: /Equipment/Create
        [HttpPost]
        public async Task<IActionResult> Create(Equipment equipment)
        {
            if (ModelState.IsValid)
            {
                if (equipment.LastMaintenance == null)
                {
                    equipment.LastMaintenance = DateTime.Now;
                }
                _context.Equipments.Add(equipment);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm thiết bị {equipment.Name} thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Equipment/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var item = await _context.Equipments.FindAsync(id);
            if (item != null)
            {
                item.Status = status;
                item.LastMaintenance = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật trạng thái thiết bị {item.Name} thành: {status}";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Equipment/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Equipments.FindAsync(id);
            if (item != null)
            {
                _context.Equipments.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa thiết bị {item.Name}!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
