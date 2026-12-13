using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Controllers
{
    public class AssessmentController : Controller
    {
        private readonly GymDbContext _context;

        public AssessmentController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.Assessments
                .Include(x => x.Member)
                .ToListAsync();

            return View(data);
        }

        public IActionResult Create()
        {
            ViewBag.MemberId =
                new SelectList(_context.Members,
                               "Id",
                               "FullName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Assessment assessment)
        {
            // Tính BMI
            assessment.BMI =
                assessment.Weight /
                Math.Pow(assessment.Height / 100.0, 2);

            // Tính điểm InBody đơn giản
            assessment.Score = 100;

            // Trừ điểm nếu mỡ cao
            if (assessment.BodyFat > 30)
            {
                assessment.Score -= 20;
            }

            // Trừ điểm nếu cơ thấp
            if (assessment.MuscleMass < 20)
            {
                assessment.Score -= 20;
            }

            // Xếp loại
            if (assessment.Score >= 90)
                assessment.Result = "Xuất sắc";
            else if (assessment.Score >= 80)
                assessment.Result = "Tốt";
            else if (assessment.Score >= 70)
                assessment.Result = "Khá";
            else if (assessment.Score >= 50)
                assessment.Result = "Trung bình";
            else
                assessment.Result = "Cần cải thiện";

            assessment.AssessmentDate = DateTime.Now;

            _context.Assessments.Add(assessment);

            await _context.SaveChangesAsync();

            if (assessment.Score >= 80)
            {
                Certificate certificate = new Certificate
                {
                    MemberId = assessment.MemberId,
                    IssueDate = DateTime.Now,
                    Result = assessment.Result,
                    CertificateCode =
                        "CERT-" + DateTime.Now.Ticks
                };

                _context.Certificates.Add(certificate);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Report",
                new { id = assessment.Id });
        }

        public async Task<IActionResult> Report(int id)
        {
            var assessment =
                await _context.Assessments
                .Include(x => x.Member)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (assessment == null)
                return NotFound();

            return View(assessment);
        }
    }
}