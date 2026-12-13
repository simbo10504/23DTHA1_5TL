using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Assessment
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public Member? Member { get; set; }

        public DateTime AssessmentDate { get; set; }

        public double Height { get; set; }

        public double Weight { get; set; }

        public double MuscleMass { get; set; }

        public double BodyFat { get; set; }

        public double BMI { get; set; }

        public double Score { get; set; }

        public string? Result { get; set; }

        public string? Note { get; set; }
    }
}