using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên thiết bị")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Phân loại")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Tình trạng")]
        public string Status { get; set; } = "Hoạt động tốt";

        [Display(Name = "Khu vực / Vị trí")]
        public string? Location { get; set; }

        [Display(Name = "Bảo trì gần nhất")]
        public DateTime? LastMaintenance { get; set; }
    }
}
