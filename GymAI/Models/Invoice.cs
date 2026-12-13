using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymAI.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public Member? Member { get; set; }

        [Display(Name = "Ngày lập hóa đơn")]
        public DateTime InvoiceDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }
    }
}