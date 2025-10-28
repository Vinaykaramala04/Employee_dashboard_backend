using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interface;
using EmployeeManagementSystem.Models;

public class ProjectService
{
    private readonly IProjectRepository _repo;

    public ProjectService(IProjectRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ProjectGetDto>> GetAllProjectsAsync()
        => await _repo.GetAllAsync();

    public async Task<ProjectGetDto?> GetProjectByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<Project> AddProjectAsync(ProjectDto dto)
        => await _repo.AddAsync(dto);

    public async Task<Project?> UpdateProjectAsync(int id, ProjectDto dto)
        => await _repo.UpdateAsync(id, dto);

    public async Task<bool> DeleteProjectAsync(int id)
        => await _repo.DeleteAsync(id);
}
