using System;

namespace GymAI.Models
{
    public class ManualCheckIn
    {
        public int Id { get; set; }

        public string MemberName { get; set; }

        public string PackageName { get; set; }

        public DateTime CheckInTime { get; set; }

        public string Status { get; set; }
    }
}