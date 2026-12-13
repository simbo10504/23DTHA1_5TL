using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Controllers
{
    public class PaymentController : Controller
    {
        private readonly GymDbContext _context;

        public PaymentController(GymDbContext context)
        {
            _context = context;
        }

        // Danh sách thanh toán
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .Include(x => x.Member)
                .ToListAsync();

            return View(payments);
        }

        // GET
        // GET
        public IActionResult Create(int? memberId)
        {
            ViewBag.MemberId = new SelectList(
                _context.Members,
                "Id",
                "FullName",
                memberId);

            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            payment.PaymentDate = DateTime.Now;

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            Invoice invoice = new Invoice
            {
                MemberId = payment.MemberId,
                InvoiceDate = DateTime.Now,
                TotalAmount = payment.Amount,
                Note = payment.Description
            };

            _context.Invoices.Add(invoice);

            await _context.SaveChangesAsync();

            return RedirectToAction(
                "Details",
                "Invoice",
                new { id = invoice.Id });
        }
        [HttpGet]
        public async Task<JsonResult> GetMemberPrice(int memberId)
        {
            var member = await _context.Members
                .Include(x => x.Package)
                .Include(x => x.Trainer)
                .FirstOrDefaultAsync(x => x.Id == memberId);

            if (member == null)
                return Json(0);

            decimal total =
                (member.Package?.Price ?? 0)
                + (member.Trainer?.Price ?? 0);

            return Json(total);
        }

        public async Task<JsonResult> GetAmount(int memberId)
        {
            var member = await _context.Members
                .Include(x => x.Package)
                .Include(x => x.Trainer)
                .FirstOrDefaultAsync(x => x.Id == memberId);

            decimal packagePrice = member?.Package?.Price ?? 0;
            decimal trainerPrice = member?.Trainer?.Price ?? 0;

            return Json(packagePrice + trainerPrice);
        }
    }
}