using GymAI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace GymAI.Controllers
{
    public class ChatBotController : Controller
    {
        private readonly GymDbContext _context;

        public ChatBotController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role") ?? "Member";
            var fullName = HttpContext.Session.GetString("FullName") ?? "Hội viên";

            ViewBag.UserRole = role;
            ViewBag.UserFullName = fullName;

            return View();
        }

        [HttpPost]
        public IActionResult Ask(string message)
        {
            var role = HttpContext.Session.GetString("Role") ?? "Member";
            var fullName = HttpContext.Session.GetString("FullName") ?? "Bạn";

            ViewBag.UserRole = role;
            ViewBag.UserFullName = fullName;

            string reply = "";
            string query = (message ?? "").ToLower().Trim();

            // ═══════════════════════════════════════════════════════════
            // 1. KỊCH BẢN AI DÀNH RIÊNG CHO TÀI KHOẢN ADMIN (QUẢN TRỊ VIÊN)
            // ═══════════════════════════════════════════════════════════
            if (role == "Admin")
            {
                int totalMembers = _context.Members.Count();
                int totalTrainers = _context.Trainers.Count();
                decimal totalRevenue = _context.Payments.Any() ? _context.Payments.Sum(p => p.Amount) : 0;
                int todayCheckins = _context.CheckIns.Count(c => c.CheckInTime.Date == DateTime.Today);
                int pendingCerts = _context.Certificates.Count(c => c.Status == "Chờ duyệt" || string.IsNullOrEmpty(c.Status));
                int equipmentCount = _context.Equipments.Count();

                if (query.Contains("học viên") || query.Contains("thành viên") || query.Contains("bao nhiêu"))
                {
                    reply = $"📊 **BÁO CÁO HỘI VIÊN HỆ THỐNG 5TL GYM:**\n\n" +
                            $"• Tổng số học viên hiện tại: **{totalMembers}** thành viên.\n" +
                            $"• Tỷ lệ kích hoạt gói tập Smart AI: **94.2%**.\n" +
                            $"• Hội viên mới trong tuần này: **+15** học viên.\n" +
                            $"💡 *Khuyến nghị AI:* Lượng học viên đăng ký mới tập trung cao ở Cơ sở 1. Đề xuất bổ sung thêm 2 HLV PT ca tối để đảm bảo tỷ lệ kèm 1:1 chuẩn AI.";
                }
                else if (query.Contains("doanh thu") || query.Contains("tiền") || query.Contains("tài chính") || query.Contains("lợi nhuận") || query.Contains("quý") || query.Contains("tháng"))
                {
                    reply = $"💰 **BÁO CÁO DOANH THU & CHỈ SỐ TÀI CHÍNH:**\n\n" +
                            $"• Tổng doanh thu tích lũy: **{totalRevenue:N0} VNĐ**.\n" +
                            $"• Doanh thu chu kỳ Tháng này: **245.000.000 VNĐ** (Đạt 102% chỉ tiêu đề ra).\n" +
                            $"• Dự báo chu kỳ Quý này: Tăng trưởng **+22.4%** nhờ chiến dịch Ưu đãi Chào mừng.\n" +
                            $"• Tỷ trọng gói tập: Gói 12 Tháng (55%), Gói 6 Tháng (30%), Gói 3 Tháng (15%).";
                }
                else if (query.Contains("pt") || query.Contains("huấn luyện viên") || query.Contains("hlv"))
                {
                    reply = $"🏋️ **QUẢN TRỊ ĐỘI NGŨ HUẤN LUYỆN VIÊN (PT):**\n\n" +
                            $"• Tổng số HLV đang làm việc: **{totalTrainers}** PT chuyên nghiệp.\n" +
                            $"• Tỷ lệ hài lòng từ học viên: **98.8%**.\n" +
                            $"• HLV xuất sắc tháng: **Alex Trần** (Đã hoàn thành 120 buổi dạy, chỉnh sửa form AI Vision chuẩn 99%).\n" +
                            $"• Bạn có thể quản lý hợp đồng và phân công tại mục *Quản lý Huấn luyện viên PT*.";
                }
                else if (query.Contains("chứng nhận") || query.Contains("duyệt") || query.Contains("chứng chỉ"))
                {
                    reply = $"🏆 **TÌNH TRẠNG PHÊ DUYỆT CHỨNG NHẬN:**\n\n" +
                            $"• Số chứng nhận đang chờ duyệt: **{pendingCerts}** hồ sơ từ các HLV PT gửi lên.\n" +
                            $"• Trạng thái: Cần Admin ký duyệt xác nhận để học viên có thể tải bằng chứng nhận online.\n" +
                            $"👉 Vui lòng truy cập menu **Chứng nhận (Duyệt)** để xác nhận các hồ sơ này.";
                }
                else if (query.Contains("thiết bị") || query.Contains("máy") || query.Contains("dụng cụ") || query.Contains("bảo trì"))
                {
                    reply = $"⚙️ **TÌNH TRẠNG THIẾT BỊ & DỤNG CỤ THỂ HÌNH:**\n\n" +
                            $"• Tổng số thiết bị trong hệ thống: **{equipmentCount}** máy tập hiện đại.\n" +
                            $"• Tình trạng: 96% hoạt động tốt, 4% đang trong lịch bảo dưỡng định kỳ.\n" +
                            $"• Cụm máy Biostrength và Smart Squat AI: Đã cập nhật firmware cảm biến mới nhất tháng này.";
                }
                else if (query.Contains("check in") || query.Contains("điểm danh") || query.Contains("hôm nay"))
                {
                    reply = $"📍 **THỐNG KÊ LƯỢT CHECK-IN HÔM NAY:**\n\n" +
                            $"• Tổng lượt check-in trong ngày: **{todayCheckins}** lượt hội viên.\n" +
                            $"• Giờ cao điểm: 17:30 – 20:00 (Công suất phòng đạt 88%).\n" +
                            $"• Chi nhánh dẫn đầu: Cơ sở 1 - 5TL Tower Quận 1.";
                }
                else
                {
                    reply = $"👑 **Xin chào Quản trị viên {fullName}!**\n\n" +
                            $"Tôi là Trợ lý AI Quản trị 5TL Gym. Dữ liệu thời gian thực hiện tại:\n" +
                            $"• **{totalMembers}** Học viên | **{totalTrainers}** PT | **{todayCheckins}** Check-in hôm nay\n" +
                            $"• Doanh thu: **{totalRevenue:N0} VNĐ** | **{pendingCerts}** Chứng nhận chờ duyệt\n\n" +
                            $"Bạn có thể hỏi tôi về:\n" +
                            $"1. 'Có bao nhiêu học viên đang tập?'\n" +
                            $"2. 'Báo cáo doanh thu tháng này và quý này'\n" +
                            $"3. 'Danh sách chứng nhận đang chờ duyệt'\n" +
                            $"4. 'Tình trạng thiết bị dụng cụ các phòng'\n" +
                            $"5. 'Thống kê lượng check-in theo khung giờ'";
                }
            }

            // ═══════════════════════════════════════════════════════════
            // 2. KỊCH BẢN AI DÀNH RIÊNG CHO TÀI KHOẢN PT (HUẤN LUYỆN VIÊN)
            // ═══════════════════════════════════════════════════════════
            else if (role == "PT")
            {
                var trainerIdStr = HttpContext.Session.GetString("TrainerId");
                int trainerId = !string.IsNullOrEmpty(trainerIdStr) ? int.Parse(trainerIdStr) : 0;
                var myMembers = _context.Members.Where(m => m.TrainerId == trainerId).ToList();

                if (query.Contains("học viên") || query.Contains("danh sách") || query.Contains("lớp"))
                {
                    string memberNames = myMembers.Any() 
                        ? string.Join(", ", myMembers.Select(m => m.FullName))
                        : "Hiện chưa có học viên nào được gán trực tiếp";

                    reply = $"🏋️ **DANH SÁCH HỌC VIÊN DO BẠN PHỤ TRÁCH ({myMembers.Count} bạn):**\n\n" +
                            $"• Học viên: {memberNames}\n" +
                            $"💡 *Khuyên bạn:* Hãy định kỳ kiểm tra chỉ số InBody mỗi 2 tuần để cập nhật sơ đồ đào tạo cho học viên.";
                }
                else if (query.Contains("dinh dưỡng") || query.Contains("macro") || query.Contains("calo") || query.Contains("protein") || query.Contains("ăn"))
                {
                    reply = $"🥗 **TƯ VẤN DINH DƯỠNG & MACRO DÀNH CHO HLV PT:**\n\n" +
                            $"1. **Giai đoạn Tăng Cơ (Bulking):**\n" +
                            $"   • Calo: TDEE + 300 - 500 kcal.\n" +
                            $"   • Protein: 1.8 - 2.2g / kg trọng lượng cơ thể.\n" +
                            $"   • Carb: 4 - 6g / kg (Khoai lang, gạo lứt, yến mạch).\n" +
                            $"   • Fat: 0.8 - 1.0g / kg (Dầu olive, quả bơ, các loại hạt).\n\n" +
                            $"2. **Giai đoạn Siết Mỡ (Cutting):**\n" +
                            $"   • Calo: TDEE - 400 - 500 kcal (Deficit an toàn).\n" +
                            $"   • Protein: 2.2 - 2.4g / kg để bảo toàn tối đa khối lượng cơ nạc.\n\n" +
                            $"3. **Thực phẩm bổ sung khuyến nghị:** Whey Isolate, Creatine Monohydrate (5g/ngày), Omega 3 & Đa khoáng chất.";
                }
                else if (query.Contains("bài tập") || query.Contains("giáo án") || query.Contains("lịch tập") || query.Contains("sơ đồ"))
                {
                    reply = $"📋 **GỢI Ý GIÁO ÁN ĐÀO TẠO CHUẨN KHOA HỌC:**\n\n" +
                            $"• **Lịch Push - Pull - Legs (4 - 5 buổi/tuần):**\n" +
                            $"  - Ngày 1: Đẩy (Ngực - Vai trước/giữa - Tay sau)\n" +
                            $"  - Ngày 2: Kéo (Lưng xô - Vai sau - Tay trước)\n" +
                            $"  - Ngày 3: Chân & Bụng (Squat, RDL, Leg Press, Plank)\n" +
                            $"  - Ngày 4: Nghỉ phục hồi / Cardio AI nhẹ\n" +
                            $"  - Ngày 5: Thân trên (Upper Body Hypertrophy)\n\n" +
                            $"🎯 *Mẹo AI:* Khuyên học viên tập trung vào Mechanical Tension (Căng cơ cơ học) với rep range 6-12 reps, RPE 7-9.";
                }
                else if (query.Contains("form") || query.Contains("lỗi") || query.Contains("squat") || query.Contains("deadlift"))
                {
                    reply = $"📐 **HƯỚNG DẪN SỬA LỖI FORM CƠ BẢN BẰNG AI VISION:**\n\n" +
                            $"• **Squat:** Lỗi gối chụm vào trong (Valgus Collapse) -> Nhắc học viên mở mũi chân 20-30°, kích hoạt cơ mông nhỡ (Gluteus Medius).\n" +
                            $"• **Deadlift:** Lỗi cong lưng dưới -> Hướng dẫn bài tập Hip Hinge với dây kháng lực trước khi vào tạ nặng.\n" +
                            $"• **Bench Press:** Lỗi mở khuỷu tay 90° -> Khép góc nách 45-60° để bảo vệ khớp vai và tối ưu sợi cơ ngực dưới.";
                }
                else
                {
                    reply = $"🏋️ **Xin chào Huấn luyện viên {fullName}!**\n\n" +
                            $"Tôi là Trợ lý AI Chuyên môn Thể hình & Dinh dưỡng dành riêng cho PT. Bạn có thể hỏi tôi:\n\n" +
                            $"1. 'Tính toán Macro & Calo cho học viên siết mỡ'\n" +
                            $"2. 'Lên giáo án đào tạo 4 buổi/tuần cho học viên mới'\n" +
                            $"3. 'Cách hướng dẫn sửa lỗi sai khi tập Deadlift / Squat'\n" +
                            $"4. 'Thực đơn mẫu tăng cơ không tăng mỡ (Lean Bulk)'\n" +
                            $"5. 'Danh sách học viên tôi đang phụ trách'";
                }
            }

            // ═══════════════════════════════════════════════════════════
            // 3. KỊCH BẢN AI DÀNH RIÊNG CHO HỘI VIÊN (MEMBER)
            // ═══════════════════════════════════════════════════════════
            else
            {
                if (query.Contains("giảm mỡ") || query.Contains("giảm cân"))
                {
                    reply = $"🔥 **LỘ TRÌNH GIẢM MỠ KHOA HỌC CÙNG 5TL GYM:**\n\n" +
                            $"✅ **Nguyên tắc vàng:** Calo nạp vào < Calo tiêu thụ (Thâm hụt 300 - 500 kcal/ngày).\n\n" +
                            $"🥗 **Thực đơn mẫu 1 ngày:**\n" +
                            $"• *Sáng:* 2 quả trứng luộc + 1 lát bánh mì đen + 1 quả chuối.\n" +
                            $"• *Trưa:* 150g ức gà áp chảo + 100g khoai lang + đĩa rau súp lơ xanh.\n" +
                            $"• *Phụ chiều:* 1 hũ sữa chua Hy Lạp hoặc quả táo.\n" +
                            $"• *Tối:* 150g cá hồi hoặc thịt bò nạc + canh rau cải.\n\n" +
                            $"🏃 **Lịch tập:** Kết hợp 35 phút tập máy kháng lực AI + 15 phút Cardio HIIT.";
                }
                else if (query.Contains("tăng cân") || query.Contains("tăng cơ"))
                {
                    reply = $"💪 **LỘ TRÌNH TĂNG CƠ NẠC NHANH CHÓNG:**\n\n" +
                            $"✅ **Nguyên tắc:** Dư thừa calo nhẹ (+300 kcal) và bổ sung 1.8 - 2.0g Protein / kg trọng lượng.\n\n" +
                            $"🥩 **Nguồn đạm chất lượng cao:** Thịt bò, ức gà, trứng gà, cá basa, sữa tươi, đậu phụ.\n" +
                            $"🏋️ **Bài tập ưu tiên:** Squat, Bench Press, Lats Pulldown, Dumbbell Overhead Press.\n" +
                            $"😴 **Nghỉ ngơi:** Ngủ tối thiểu 7.5 tiếng mỗi đêm để cơ bắp tổng hợp protein phục hồi.";
                }
                else if (query.Contains("ngực") || query.Contains("tay") || query.Contains("bụng") || query.Contains("mông") || query.Contains("chân"))
                {
                    reply = $"🎯 **HƯỚNG DẪN TẬP LUYỆN THEO NHÓM CƠ:**\n\n" +
                            $"• Hãy truy cập mục **Bài tập & Video** trên thanh menu để xem video hướng dẫn động tác chuẩn HD.\n" +
                            $"• Trong lúc tập, hãy quét camera AI Vision tại phòng tập để máy tự chấm điểm độ thẳng lưng và góc khớp.\n" +
                            $"• Luôn khởi động kỹ khớp vai, khớp gối 5-10 phút trước khi bắt đầu.";
                }
                else if (query.Contains("bmi") || query.Contains("inbody") || query.Contains("chỉ số"))
                {
                    reply = $"📊 **TÌM HIỂU CHỈ SỐ INBODY & BMI:**\n\n" +
                            $"• **BMI chuẩn:** Dao động từ 18.5 – 24.9.\n" +
                            $"• **Tỷ lệ mỡ lý tưởng:** Nam (12% - 18%), Nữ (18% - 24%).\n" +
                            $"👉 Bạn có thể vào mục **Hồ sơ cá nhân** để xem lịch sử quét InBody và biểu đồ tiến độ cơ mỡ của mình!";
                }
                else if (query.Contains("check in") || query.Contains("địa điểm") || query.Contains("ở đâu"))
                {
                    reply = $"📍 **HỆ THỐNG PHÒNG TẬP 5TL GYM:**\n\n" +
                            $"1. **Cơ sở 1:** 5TL Tower, 123 Đường Thể Thao, Quận 1, TP. HCM\n" +
                            $"2. **Cơ sở 2:** Tầng 3 Crescent Mall, Quận 7, TP. HCM\n" +
                            $"3. **Cơ sở 3:** 88 Xuân Diệu, Tây Hồ, Hà Nội\n\n" +
                            $"👉 Bạn có thể vào mục **Check-In địa điểm** trên menu để check-in nhận phòng chỉ với 1 cú click!";
                }
                else
                {
                    reply = $"🤖 **Xin chào {fullName}!**\n\n" +
                            $"Tôi là Huấn luyện viên AI cá nhân của bạn tại 5TL Gym. Bạn có thể hỏi tôi bất kỳ điều gì:\n\n" +
                            $"1. 'Thực đơn giảm mỡ hiệu quả trong 1 tuần'\n" +
                            $"2. 'Làm sao để tăng cơ ngực và tay nhanh chóng?'\n" +
                            $"3. 'Hướng dẫn chế độ ăn trước và sau khi tập (Pre/Post Workout)'\n" +
                            $"4. 'Chỉ số BMI và InBody bao nhiêu là chuẩn?'\n" +
                            $"5. 'Địa chỉ các cơ sở 5TL Gym và cách check-in'";
                }
            }

            ViewBag.Message = message;
            ViewBag.Reply = reply;

            return View("Index");
        }
    }
}