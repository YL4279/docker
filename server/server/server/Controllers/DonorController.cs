using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.BLL.Interface;
using server.Models.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        private readonly ILogger<DonorController> _logger;
        public DonorController(IDonorService donorService, ILogger<DonorController> logger)
        {
            this._donorService = donorService;
            this._logger = logger;
        }

        // GET: api/<DonorController>
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<IEnumerable<DonorDTO>>> Get([FromQuery] string? name, [FromQuery] string? email, [FromQuery] string? giftName)
        {
            _logger.LogInformation("Fetching all donors ");
            var donors = await _donorService.GetDonors(name, email, giftName);
            return Ok(donors);
        }

        // GET api/<DonorController>/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<DonorDTO?>> Get(int id)
        {
            _logger.LogInformation($"Fetching donor with id: {id}");
            var donor = await _donorService.GetDonorById(id);
            return Ok(donor);
        }



        // POST api/<DonorController>
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Post([FromBody] DonorDTO donorDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation($"Adding new donor: {donorDTO.FirstName} {donorDTO.LastName}");
            _logger.LogDebug($"debug - Donor details :{donorDTO.FirstName} - {donorDTO.LastName} ");
            await _donorService.Post(donorDTO);
            return CreatedAtAction(nameof(Get), new { id = donorDTO.Id }, donorDTO);
        }

        // PUT api/<DonorController>/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Put(int id, [FromBody] DonorDTO donorDTO)
        {
            _logger.LogInformation($"Updating donor id: {id}");
            _logger.LogDebug($"put Donor: {donorDTO.FirstName} {donorDTO.LastName}");
            var updated = await _donorService.Put(id, donorDTO);
            return Ok(updated);
        }

        // DELETE api/<DonorController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation($"Deleting donor id: {id}");
            await _donorService.Delete(id);
            return Ok();
        }
    }
    
}
