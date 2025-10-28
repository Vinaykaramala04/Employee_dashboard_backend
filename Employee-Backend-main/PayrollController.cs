using EmployeeManagementSystem.DTO;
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
    public class PayrollController : ControllerBase
    {
        private readonly PayrollService _payrollService;

        public PayrollController(PayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,HR,Manager")]
        public async Task<IActionResult> GetAll()
        {
            var payrolls = await _payrollService.GetAllPayrollsAsync();
            return Ok(payrolls);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,HR,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            var payroll = await _payrollService.GetPayrollByIdAsync(id);
            if (payroll == null)
                return NotFound();
            return Ok(payroll);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin,HR")]
        public async Task<IActionResult> Create([FromBody] PayrollDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _payrollService.AddPayrollAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.PayrollId }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager,HR")]
        public async Task<IActionResult> Update(int id, [FromBody] PayrollDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _payrollService.UpdatePayrollAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _payrollService.DeletePayrollAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    [HttpPut("{id}/approve")]
    [Authorize(Roles = "HR,Manager,Admin")]
    public async Task<IActionResult> ApprovePayroll(int id, [FromQuery] bool isApproved)
    {
      int approverId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? throw new Exception("User ID not found in token"));

      var result = await _payrollService.ApprovePayrollAsync(id, approverId, isApproved);
      if (result == null) return NotFound();

      return Ok(result);
    }


    // Add to PayrollController (keep existing methods unchanged)
    [HttpGet("search")]
    [Authorize(Roles = "Admin,HR,Manager")]
    public async Task<IActionResult> SearchPayrolls([FromQuery] string? searchTerm = null,
                                                   [FromQuery] string? status = null,
                                                   [FromQuery] string? role = null)
    {
      var payrolls = await _payrollService.SearchPayrollsAsync(searchTerm, status, role);
      return Ok(payrolls);
    }


  }
}
