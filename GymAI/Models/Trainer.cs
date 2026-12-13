using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Trainer
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Họ tên PT")]
        public string FullName { get; set; }

        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Display(Name = "Chuyên môn")]
        public string Specialty { get; set; }

        [Display(Name = "Kinh nghiệm")]
        public string Experience { get; set; }

        [Display(Name = "Gói PT")]
        public string PTPackage { get; set; }

        [Display(Name = "Giá PT")]
        public decimal Price { get; set; }

        public ICollection<Member>? Members { get; set; }

    }
}