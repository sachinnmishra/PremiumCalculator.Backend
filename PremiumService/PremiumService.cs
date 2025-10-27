using PremiumCalculator.Models;

namespace PremiumCalculator.PremiumService
{
    public class PremiumService: IPremiumService
    {
        private readonly Dictionary<string, decimal> _occupationFactors = new()
        {
            { "Professional", 1.5m },
            { "White Collar", 2.25m },
            { "Light Manual", 11.50m },
            { "Heavy Manual", 31.75m }
        };

        private readonly Dictionary<string, string> _occupationRatings = new()
        {
            { "Cleaner", "Light Manual" },
            { "Doctor", "Professional" },
            { "Author", "White Collar" },
            { "Farmer", "Heavy Manual" },
            { "Mechanic", "Heavy Manual" },
            { "Florist", "Light Manual" },
            { "Other", "Heavy Manual" }
        };

        public async Task<decimal> CalculatePremium(PremiumRequest request)
        {
            if (!_occupationRatings.TryGetValue(request.Occupation, out var rating))
            {
                throw new ArgumentException("Invalid occupation");
            }

            if (!_occupationFactors.TryGetValue(rating, out var factor))
            {
                throw new ArgumentException("Invalid occupation rating");
            }

            // Formula: (Death Cover amount * Occupation Rating Factor * Age) / 1000 * 12
            return (request.DeathCoverAmount * factor * request.AgeNextBirthday) / 1000 * 12;
        }
    }
}
