using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Gói tập")]
        public int? PackageId { get; set; }

        public Package? Package { get; set; }

        [Display(Name = "Cân nặng")]
        public double Weight { get; set; }

        [Display(Name = "Chiều cao")]
        public double Height { get; set; }

        [Display(Name = "Ngày đăng ký")]
        public DateTime RegisterDate { get; set; }

        [Display(Name = "Ngày hết hạn")]
      

        public string? PackageStatus { get; set; }

        [Display(Name = "Ngày hết hạn")]
        public DateTime ExpiredDate { get; set; }

        public int? TrainerId { get; set; }

        public Trainer? Trainer { get; set; }

        [Display(Name = "Ngày sinh")]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Sơ đồ đào tạo / Giáo án")]
        public string? TrainingPlan { get; set; }

        // Tính chỉ số BMI tự động: Cân nặng (kg) / (Chiều cao (m) ^ 2)
        public double CalculatedBMI
        {
            get
            {
                if (Height <= 0 || Weight <= 0) return 0;
                double heightInMeters = Height / 100.0;
                return Math.Round(Weight / (heightInMeters * heightInMeters), 1);
            }
        }

        public string BMICategory
        {
            get
            {
                double bmi = CalculatedBMI;
                if (bmi <= 0) return "Chưa có chỉ số";
                if (bmi < 18.5) return "Thiếu cân (Gầy)";
                if (bmi < 24.9) return "Cân đối (Lý tưởng)";
                if (bmi < 29.9) return "Thừa cân (Cần siết mỡ)";
                return "Béo phì (Cần tập giảm mỡ ngay)";
            }
        }
    }
}