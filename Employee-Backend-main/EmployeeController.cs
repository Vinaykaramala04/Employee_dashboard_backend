using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
  [Route("api/[controller]")]
  [Authorize]
  [ApiController]
  public class EmployeeController : ControllerBase
  {
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
      _employeeService = employeeService;
    }


    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll()
    {
      var employees = await _employeeService.GetAllEmployeesAsync();
      return Ok(employees);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int id)
    {
      var employee = await _employeeService.GetEmployeeByIdAsync(id);
      if (employee == null)
        return NotFound();
      return Ok(employee);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromForm] EmployeeDto employeedto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(ModelState);

        // Handle file upload
        if (employeedto.ProfileImage != null && employeedto.ProfileImage.Length > 0)
        {
          var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
          if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

          var fileName = Guid.NewGuid().ToString() + Path.GetExtension(employeedto.ProfileImage.FileName);
          var filePath = Path.Combine(uploadsFolder, fileName);

          using (var stream = new FileStream(filePath, FileMode.Create))
          {
            await employeedto.ProfileImage.CopyToAsync(stream);
          }

          // ✅ Save absolute URL
          var baseUrl = $"{Request.Scheme}://{Request.Host}";
          employeedto.ProfileImagePath = $"{baseUrl}/images/{fileName}";
        }

        var createdEmployee = await _employeeService.AddEmployeeAsync(employeedto);
        return CreatedAtAction(nameof(GetById), new { id = createdEmployee.EmployeeId }, createdEmployee);
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Internal server error: {ex.Message}");
      }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromForm] EmployeeDto employeedto)
    {
      if (!ModelState.IsValid)
        return BadRequest(ModelState);

      // Handle file upload if new file is provided
      if (employeedto.ProfileImage != null && employeedto.ProfileImage.Length > 0)
      {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(employeedto.ProfileImage.FileName);
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await employeedto.ProfileImage.CopyToAsync(stream);
        }

        // ✅ Save absolute URL
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        employeedto.ProfileImagePath = $"{baseUrl}/images/{fileName}";
      }

      var updatedEmployee = await _employeeService.UpdateEmployeeAsync(id, employeedto);
      if (updatedEmployee == null)
        return NotFound();

      return Ok(updatedEmployee);
    }



    [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> ApproveEmployee(int id)
    {
      // Approver = current logged-in user (from JWT claim)
      // ✅ Read approverId safely from JWT
      var employeeIdClaim = User.FindFirst("EmployeeId");
      if (employeeIdClaim == null)
      {
        return Unauthorized("EmployeeId claim missing in token");
      }
      var approverId = int.Parse(employeeIdClaim.Value);


      var approvedEmployee = await _employeeService.ApproveEmployeeAsync(id, approverId);
      if (approvedEmployee == null)
        return NotFound();

      return Ok(approvedEmployee);
    }


  }
}
