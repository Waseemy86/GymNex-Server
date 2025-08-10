using System.ComponentModel.DataAnnotations.Schema;

namespace GymNexApi.Models
{
    public class WorkoutExercise
    {
        public int WorkoutExerciseId { get; set; }
        public int WorkoutId { get; set; }
        public string ExerciseName { get; set; }
        public int? Sets { get; set; }
        public int? Reps { get; set; }
        public int? RestTimeSeconds { get; set; }
        public string? Instructions { get; set; }

        // Navigation property
        [ForeignKey("WorkoutId")]
        public virtual Workout? Workout { get; set; }
    }
}