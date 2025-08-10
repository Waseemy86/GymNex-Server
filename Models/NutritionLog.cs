using System.ComponentModel.DataAnnotations.Schema;

namespace GymNexApi.Models
{
    public class NutritionLog
    {
        public int NutritionLogId { get; set; }
        public int UserId { get; set; }
        public DateTime LogDate { get; set; }
        public string MealDescription { get; set; }
        public int? EstimatedCalories { get; set; }
        public int? ProteinGrams { get; set; }
        public string? AI_Feedback { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}