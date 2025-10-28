using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class MedicalClaimController : ControllerBase
    {
        private readonly MedicalClaimService _service;
    private readonly IMedicalClaimRepository _repo;

        public MedicalClaimController(MedicalClaimService service,IMedicalClaimRepository repo)
        {
            _service = service;
      _repo = repo;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var claims = await _service.GetAllAsync();
            return Ok(claims);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var claim = await _service.GetByIdAsync(id);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] MedicalClaimDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var claim = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = claim.ClaimId }, claim);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicalClaimDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var claim = await _service.UpdateAsync(id, dto);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "HR,Manager,Admin")]
    public async Task<IActionResult> ApproveClaim(int id, [FromQuery] bool isApproved)
    {
      int approverId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? throw new Exception("User ID not found in token"));
      // from JWT or auth claim

      var result = await _repo.ApproveClaimAsync(id, approverId, isApproved);
      if (result == null) return NotFound();

      return Ok(result);
    }

  }
}
