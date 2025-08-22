using Microsoft.AspNetCore.Mvc;
using HelloWorldAPI.Data;
using HelloWorldAPI.Models;
using System.Linq;

namespace HelloWorldAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
    private readonly CandidateRepository _repository;
    private readonly AppDbContext _context;

        public CandidatesController(CandidateRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCandidates()
        {
            try
            {
                var candidates = _repository.GetTopCandidates(10);
                return Ok(candidates);
            }
            catch (Exception ex)
            {
                // Log the exception as needed
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("ef")]
        public IActionResult GetCandidatesEf()
        {
            try
            {
                var candidates = _context.Candidate
                    .OrderBy(c => c.CandidateID)
                    .Take(10)
                    .ToList();
                return Ok(candidates);
            }
            catch (Exception ex)
            {
                // Log the exception as needed
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
