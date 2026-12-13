using GymAI.Data;
using GymAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GymAI.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly GymDbContext _context;

        public WorkoutController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? group, string? search)
        {
            // Seed dữ liệu bài tập phong phú nếu chưa đủ
            if (!_context.Workouts.Any(w => w.MuscleGroup == "Ngực"))
            {
                _context.Workouts.AddRange(
                    new Workout { Name = "Barbell Bench Press (Đẩy ngực tạ đòn)", MuscleGroup = "Ngực", Description = "Tối ưu hóa sợi cơ ngực lớn, giữ vai mở góc 45-60 độ, kiểm soát hạ tạ 2 giây.", VideoUrl = "https://www.youtube.com/embed/rT7DgCr-3pg" },
                    new Workout { Name = "Incline Dumbbell Press (Đẩy ngực trên)", MuscleGroup = "Ngực", Description = "Tập trung phát triển phần ngực trên và cơ vai trước, góc nghiêng ghế 30 độ.", VideoUrl = "https://www.youtube.com/embed/8iPEnn-ltC8" },
                    new Workout { Name = "Lat Pulldown (Kéo xô máy)", MuscleGroup = "Lưng", Description = "Kéo thanh xô hướng về xương ức, siết chặt cơ xô ở điểm cuối 1 giây.", VideoUrl = "https://www.youtube.com/embed/CAwf7n6Luuc" },
                    new Workout { Name = "Barbell Bent-Over Row (Kéo lưng tạ đòn)", MuscleGroup = "Lưng", Description = "Giữ lưng thẳng, góc thân người 45 độ, kéo tạ chạm rốn để kích hoạt toàn bộ lưng giữa.", VideoUrl = "https://www.youtube.com/embed/FWJR5Ve8gkQ" },
                    new Workout { Name = "Barbell Back Squat (Gánh đùi tạ đòn)", MuscleGroup = "Chân", Description = "Hạ hông xuống sâu hơn góc 90 độ, gối mở theo hướng mũi chân, gồng core chắc.", VideoUrl = "https://www.youtube.com/embed/MVMNk0HiTMg" },
                    new Workout { Name = "Romanian Deadlift (RDL - Đùi sau & Mông)", MuscleGroup = "Chân", Description = "Đẩy mông ra sau (Hip Hinge), cảm nhận cơ đùi sau căng hết cỡ trước khi kéo lên.", VideoUrl = "https://www.youtube.com/embed/JCXUYuzwNrM" },
                    new Workout { Name = "Dumbbell Lateral Raise (Dang tạ vai bên)", MuscleGroup = "Vai", Description = "Nâng tạ ngang vai, cổ tay thẳng, không dùng quán tính để cô lập cơ vai giữa.", VideoUrl = "https://www.youtube.com/embed/3VcKaXpzqRo" },
                    new Workout { Name = "Overhead Barbell Press (Đẩy vai qua đầu)", MuscleGroup = "Vai", Description = "Đẩy tạ thẳng lên đỉnh đầu, siết mông và bụng để giữ thăng bằng cột sống.", VideoUrl = "https://www.youtube.com/embed/2yjwXTZQDDI" },
                    new Workout { Name = "Barbell Bicep Curl (Cuốn tay trước tạ đòn)", MuscleGroup = "Tay", Description = "Giữ cố định cùi chỏ sát sườn, cuốn tạ lên và siết cơ bắp tay trước.", VideoUrl = "https://www.youtube.com/embed/kwG2ipFRgfo" },
                    new Workout { Name = "Tricep Rope Pushdown (Kéo cáp tay sau)", MuscleGroup = "Tay", Description = "Mở rộng 2 đầu dây cáp ở điểm dưới cùng để tối đa biên độ co cơ tay sau.", VideoUrl = "https://www.youtube.com/embed/vB5OHsJ3EME" },
                    new Workout { Name = "Plank Cơ Bản AI (Gồng cơ lõi)", MuscleGroup = "Bụng", Description = "Thẳng từ vai đến gót chân, siết chặt cơ bụng và thở đều trong 60 giây.", VideoUrl = "https://www.youtube.com/embed/ASdvN_XEl_c" }
                );
                await _context.SaveChangesAsync();
            }

            var query = _context.Workouts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(group) && group != "Tất cả")
            {
                query = query.Where(x => x.MuscleGroup == group);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Name.Contains(search) || x.Description.Contains(search));
            }

            ViewBag.SelectedGroup = group ?? "Tất cả";
            ViewBag.SearchKeyword = search ?? "";

            var workouts = await query.ToListAsync();
            return View(workouts);
        }
    }
}