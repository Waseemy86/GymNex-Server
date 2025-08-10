using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymNexApi.Models
{
    public class UserProfile
    {
        [Key]
        public int ProfileId { get; set; }
        public int UserId { get; set; }
        public decimal? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
        public string? Goal { get; set; }
        public string? ActivityLevel { get; set; }

        // Navigation property to link back to the User
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}