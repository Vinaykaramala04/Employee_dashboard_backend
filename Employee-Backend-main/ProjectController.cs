using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]

    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _service;

        public ProjectController(ProjectService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Developer,Tester")]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _service.GetAllProjectsAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager,Developer,Tester")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _service.GetProjectByIdAsync(id);
            if (project == null) return NotFound();
            return Ok(project);
        }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromForm] ProjectDto dto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      // Save thumbnail file
      if (dto.Thumbnail != null)
      {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/projects");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Thumbnail.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.Thumbnail.CopyToAsync(stream);
        }

        dto.ThumbnailPath = "/uploads/projects/" + uniqueFileName;
      }

      var project = await _service.AddProjectAsync(dto);
      return CreatedAtAction(nameof(GetById), new { id = project.ProjectId }, project);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromForm] ProjectDto dto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      if (dto.Thumbnail != null)
      {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/projects");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Thumbnail.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.Thumbnail.CopyToAsync(stream);
        }

        dto.ThumbnailPath = "/uploads/projects/" + uniqueFileName;
      }

      var project = await _service.UpdateProjectAsync(id, dto);
      if (project == null) return NotFound();

      return Ok(project);
    }


    // DELETE: api/Project/5
    [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]

        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteProjectAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
