using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly GymDbContext _context;

        public InvoiceController(GymDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Create(int paymentId)
        {
            var payment = await _context.Payments
                .Include(x => x.Member)
                .FirstOrDefaultAsync(x => x.Id == paymentId);

            if (payment == null)
            {
                return NotFound();
            }

            var invoice = new Invoice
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
                new { id = invoice.Id });
        }
        // Danh sách hóa đơn
        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoices
                .Include(x => x.Member)
                .ToListAsync();

            return View(invoices);
        }

        // Chi tiết hóa đơn
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(x => x.Member)
                    .ThenInclude(x => x.Package)
                .Include(x => x.Member)
                    .ThenInclude(x => x.Trainer)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            return View(invoice);
        }

    }
}