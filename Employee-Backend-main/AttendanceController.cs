using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceService _service;
    private readonly IAttendanceRepository _attendanceRepo;

    public AttendanceController(AttendanceService service, IAttendanceRepository attendanceRepo)
        {
            _service = service;
      _attendanceRepo = attendanceRepo;
    }


        [HttpGet]
    [Authorize(Roles = "Admin,Manager,HR,Developer,Tester")]

    public async Task<IActionResult> GetAll()
        {
            var attendances = await _service.GetAllAttendancesAsync();
            return Ok(attendances);
        }


        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var attendance = await _service.GetAttendanceByIdAsync(id);
            if (attendance == null) return NotFound();
            return Ok(attendance);
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] AttendanceDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var attendance = await _service.AddAttendanceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = attendance.AttendanceId }, attendance);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] AttendanceDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var attendance = await _service.UpdateAttendanceAsync(id, dto);
            if (attendance == null) return NotFound();

            return Ok(attendance);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAttendanceAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }

    // 🔍 NEW: search attendance by date
    [HttpGet("bydate")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime date, [FromQuery] int? employeeId)
    {
      var result = await _attendanceRepo.GetByDateAsync(date, employeeId);
      return Ok(result);
    }
  }
}
