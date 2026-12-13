using GymAI.Models;

public class BodyProgress
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public Member? Member { get; set; }

    public double Weight { get; set; }

    public double BMI { get; set; }

    public double BodyFat { get; set; }

    public DateTime RecordDate { get; set; }
}