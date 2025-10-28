using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Interface
{
    public interface IProjectRepository
    {
        Task<IEnumerable<ProjectGetDto>> GetAllAsync();
        Task<ProjectGetDto?> GetByIdAsync(int id);
        Task<Project> AddAsync(ProjectDto dto);
        Task<Project?> UpdateAsync(int id, ProjectDto dto);
        Task<bool> DeleteAsync(int id);
    }

}
