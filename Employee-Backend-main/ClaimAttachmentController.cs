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
    public class ClaimAttachmentController : ControllerBase
    {
        private readonly ClaimAttachmentService _service;

        public ClaimAttachmentController(ClaimAttachmentService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll()
        {
            var attachments = await _service.GetAllAsync();
            return Ok(attachments);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            var attachment = await _service.GetByIdAsync(id);
            if (attachment == null) return NotFound();
            return Ok(attachment);
        }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromForm] ClaimAttachmentDto dto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      // Save file to wwwroot/uploads/claims
      string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/claims");

      if (!Directory.Exists(uploadsFolder))
        Directory.CreateDirectory(uploadsFolder);

      string? uniqueFileName = null;

      if (dto.File != null)
      {
        uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.File.FileName);
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.File.CopyToAsync(stream);
        }

        dto.FilePath = "/uploads/claims/" + uniqueFileName; // for DB
      }

      var attachment = await _service.AddAsync(dto);

      return CreatedAtAction(nameof(GetById), new { id = attachment.AttachmentId }, attachment);
    }


    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(int id, [FromForm] ClaimAttachmentDto dto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      // Save new file if provided
      if (dto.File != null && dto.File.Length > 0)
      {
        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/claims");

        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.File.FileName);
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.File.CopyToAsync(stream);
        }

        dto.FilePath = "/uploads/claims/" + uniqueFileName; // update path for DB
      }

      var attachment = await _service.UpdateAsync(id, dto);
      if (attachment == null) return NotFound();

      return Ok(attachment);
    }

    [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
