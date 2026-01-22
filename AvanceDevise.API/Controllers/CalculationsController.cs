using Microsoft.AspNetCore.Mvc;
using AvanceDevise.Core.Entities;
using AvanceDevise.Core.Interfaces;

namespace AvanceDevise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculationsController : ControllerBase
    {
        private readonly ICalculationService _calculationService;
        private readonly IRepository<ResCalcul> _repo;

        public CalculationsController(ICalculationService calculationService, IRepository<ResCalcul> repo)
        {
            _calculationService = calculationService;
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Calculate([FromBody] CalculationRequest request)
        {
            try
            {
                var result = await _calculationService.CalculateAdvanceAsync(
                    request.EmployeeMatricule, 
                    request.Mois, 
                    request.Annee, 
                    request.InputAmount);
                    
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CalculationRequest
    {
        public string EmployeeMatricule { get; set; } = string.Empty;
        public int Mois { get; set; }
        public int Annee { get; set; }
        public decimal InputAmount { get; set; }
    }
}
