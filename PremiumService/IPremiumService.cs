using PremiumCalculator.Models;

namespace PremiumCalculator.PremiumService
{
    public interface IPremiumService
    {
        Task<decimal> CalculatePremium(PremiumRequest request);
    }
}
