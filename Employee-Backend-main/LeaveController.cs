using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
  [Route("api/[controller]")]
  [Authorize]
  [ApiController]
  public class LeaveController : ControllerBase
  {
    private readonly LeaveService _service;
    private readonly ILeaveRepository _leaveRepo;
    public LeaveController(LeaveService service, ILeaveRepository leaveRepo)
    {
      _service = service;
      _leaveRepo = leaveRepo;
    }

    // GET: api/Leave
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,HR")]
    public async Task<IActionResult> GetAll()
    {
      var leaves = await _service.GetAllLeavesAsync();
      return Ok(leaves);
    }

    // GET: api/Leave/employee/{employeeId}
    [HttpGet("employee/{employeeId}")]
    [Authorize]
    public async Task<IActionResult> GetByEmployeeId(int employeeId)
    {
      var leaves = await _service.GetLeavesByEmployeeIdAsync(employeeId);
      return Ok(leaves);
    }

    // GET: api/Leave/{id}
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
      var leave = await _service.GetLeaveByIdAsync(id);
      if (leave == null) return NotFound();
      return Ok(leave);
    }

    // POST: api/Leave
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] LeaveDto dto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      var leave = await _service.AddLeaveAsync(dto);
      return CreatedAtAction(nameof(GetById), new { id = leave.LeaveId }, leave);
    }

    // PUT: api/Leave/{id}/approve
    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin,Manager,HR")]
    public async Task<IActionResult> Approve(int id)
    {
      var approverId = int.Parse(User.FindFirst("EmployeeId").Value);
      var leave = await _service.ApproveLeaveAsync(id, approverId);
      if (leave == null) return NotFound();
      return Ok(leave);
    }

    // PUT: api/Leave/{id}/reject
    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Admin,Manager,HR")]
    public async Task<IActionResult> Reject(int id)
    {
      var approverId = int.Parse(User.FindFirst("EmployeeId").Value);
      var leave = await _service.RejectLeaveAsync(id, approverId);
      if (leave == null) return NotFound();
      return Ok(leave);
    }

    // DELETE: api/Leave/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
      var deleted = await _service.DeleteLeaveAsync(id);
      if (!deleted) return NotFound();

      return NoContent();
    }

    [HttpGet("bydate")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime date, [FromQuery] int? employeeId)
    {
      var result = await _leaveRepo.GetByDateAsync(date, employeeId);
      return Ok(result);
    }
  }
}
