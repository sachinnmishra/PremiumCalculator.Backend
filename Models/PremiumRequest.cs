using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PremiumCalculator.Models
{
    public class PremiumRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Age Next Birthday is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Age must be a positive number")]
        [JsonPropertyName("age")]
        public int AgeNextBirthday { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [RegularExpression(@"^(0[1-9]|1[0-2])/[0-9]{4}$", ErrorMessage = "Date of Birth must be in mm/YYYY format")]
        [JsonPropertyName("dob")]
        public string DateOfBirth { get; set; }

        [Required(ErrorMessage = "Occupation is required")]
        [JsonPropertyName("occupation")]
        public string Occupation { get; set; }

        [Required(ErrorMessage = "Death Cover Amount is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Death Cover Amount must be a positive number")]
        [JsonPropertyName("deathCover")]
        public decimal DeathCoverAmount { get; set; }
    }
}
