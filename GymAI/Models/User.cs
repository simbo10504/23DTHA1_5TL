using System.ComponentModel.DataAnnotations;

namespace GymAI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public string Role { get; set; } = "Member";

        // THÊM 2 DÒNG NÀY
        public int? TrainerId { get; set; }

        public Trainer? Trainer { get; set; }
    }
}