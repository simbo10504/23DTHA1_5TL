using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class CheckIn
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public DateTime CheckInTime { get; set; }

        [Display(Name = "Địa điểm tập luyện")]
        public string? Location { get; set; } = "Cơ sở 1: 5TL Tower, Quận 1";

        public Member? Member { get; set; }
    }
}