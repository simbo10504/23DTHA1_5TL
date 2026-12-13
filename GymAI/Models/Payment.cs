using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymAI.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public Member? Member { get; set; }

        [Display(Name = "Ngày thanh toán")]
        public DateTime PaymentDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Số tiền")]
        public decimal Amount { get; set; }

        [Display(Name = "Nội dung")]
        public string? Description { get; set; }

        [Display(Name = "Phương thức")]
        public string? Method { get; set; }
    }
}