using Microsoft.AspNetCore.Mvc;
using HackerRank1.Entities;
using HackerRank1.Services;
using System.Threading.Tasks;

namespace LibraryService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraudController : ControllerBase
    {
        private readonly IFraudService _fraudService;

        public FraudController(IFraudService fraudService)
        {
            _fraudService = fraudService;
        }

        // GET: api/fraud
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var frauds = await _fraudService.GetAllAsync();
            return Ok(frauds);
        }

        // POST: api/fraud
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Fraud fraud)
        {
            if (fraud == null) return BadRequest("Datos inválidos");

            await _fraudService.AddAsync(fraud);
            return Ok(fraud);
        }
    }
}