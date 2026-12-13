using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymAI.Models
{
    public class Package
    {
        public int Id { get; set; }

        [Display(Name = "Tên gói tập")]
        public string Name { get; set; }

        [Display(Name = "Số tháng")]
        public int DurationMonth { get; set; }

        [Display(Name = "Giá tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Display(Name = "Khuyến mãi")]
        public string Promotion { get; set; }
    }
}