using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymNexApi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }

        // Navigation properties
        public virtual UserProfile? UserProfile { get; set; }
        public virtual ICollection<Workout> Workouts { get; set; } = new List<Workout>();
        public virtual ICollection<NutritionLog> NutritionLogs { get; set; } = new List<NutritionLog>();
    }
}