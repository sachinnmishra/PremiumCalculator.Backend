using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Data;
using PremiumCalculator.Models;
using PremiumCalculator.PremiumService;

namespace PremiumCalculator.Controllers
{
    [ApiController]
    [Route("api/premium")]
    public class PremiumController : ControllerBase
    {
        private readonly IPremiumService _premiumService;
        private readonly AppDbContext _dbContext;

        public PremiumController(IPremiumService premiumService, AppDbContext dbContext)
        {
            _premiumService = premiumService;
            _dbContext = dbContext;
        }

        [HttpPost("calculate")]
        public IActionResult CalculatePremium([FromBody] PremiumRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var monthlyPremium = _premiumService.CalculatePremium(request).Result;

                // Save to database
                var entity = new PremiumCalculation
                {
                    Name = request.Name,
                    Age = (int)request.AgeNextBirthday,
                    DateOfBirth = request.DateOfBirth,
                    Occupation = request.Occupation,
                    DeathCover = request.DeathCoverAmount,
                    MonthlyPremium = monthlyPremium,
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.PremiumCalculations.Add(entity);
                _dbContext.SaveChanges();

                return Ok(new PremiumResponse { MonthlyPremium = monthlyPremium });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "An unexpected error occurred" });
            }
        }
    }
}
