using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]

    [Authorize]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentController(DepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<DepartmentGetDto>>> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<DepartmentGetDto>> GetById(int id)
        {
            var dept = await _service.GetByIdAsync(id);
            if (dept == null) return NotFound();
            return Ok(dept);
        }
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<Department>> Create([FromForm] DepartmentDto dto)
    {
      string? filePath = null;

      if (dto.IconFile != null)
      {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "departments");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.IconFile.FileName);
        filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.IconFile.CopyToAsync(stream);
        }

        filePath = $"/uploads/departments/{uniqueFileName}";
      }

      var created = await _service.AddAsync(new DepartmentDto
      {
        Name = dto.Name,
        ManagerId = dto.ManagerId,
        IconPath = filePath,
        IsActive = dto.IsActive
      });

      return CreatedAtAction(nameof(GetById), new { id = created.DepartmentId }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<Department>> Update(int id, [FromForm] DepartmentDto dto)
    {
      string? filePath = dto.IconPath; // keep old path if no new file uploaded

      if (dto.IconFile != null)
      {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "departments");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.IconFile.FileName);
        filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.IconFile.CopyToAsync(stream);
        }

        filePath = $"/uploads/departments/{uniqueFileName}";
      }

      var updated = await _service.UpdateAsync(id, new DepartmentDto
      {
        Name = dto.Name,
        ManagerId = dto.ManagerId,
        IconPath = filePath,
        IsActive = dto.IsActive
      });

      if (updated == null) return NotFound();
      return Ok(updated);
    }


    [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
