using Microsoft.AspNetCore.Mvc;
using AvanceDevise.Core.Entities;
using AvanceDevise.Core.Interfaces;

namespace AvanceDevise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatesController : ControllerBase
    {
        private readonly IRepository<TauxChange> _repository;

        public RatesController(IRepository<TauxChange> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repository.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(TauxChange rate)
        {
            await _repository.AddAsync(rate);
            await _repository.SaveChangesAsync();
            return Ok(rate);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class DeficitsController : ControllerBase
    {
        private readonly IRepository<Deficit> _repository;

        public DeficitsController(IRepository<Deficit> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repository.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Deficit deficit)
        {
            await _repository.AddAsync(deficit);
            await _repository.SaveChangesAsync();
            return Ok(deficit);
        }
    }
}
