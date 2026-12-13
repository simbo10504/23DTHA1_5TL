using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class Workout
    {
        public int Id { get; set; }

        [Display(Name = "Tên bài tập")]
        public string Name { get; set; }

        [Display(Name = "Nhóm cơ")]
        public string MuscleGroup { get; set; }

        [Display(Name = "Video Youtube")]
        public string VideoUrl { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }
    }
}