using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Certificate
    {
        public int Id { get; set; }

    public int MemberId { get; set; }

        public Member? Member { get; set; }

        public DateTime IssueDate { get; set; }

        public string? Result { get; set; }

        public string? CertificateCode { get; set; }

        [Display(Name = "Trạng thái phê duyệt")]
        public string Status { get; set; } = "Chờ duyệt"; // "Chờ duyệt", "Đã duyệt", "Từ chối"

        [Display(Name = "PT đề xuất")]
        public string? SubmittedBy { get; set; }

        [Display(Name = "Ngày phê duyệt")]
        public DateTime? ApprovedDate { get; set; }
    }

}
