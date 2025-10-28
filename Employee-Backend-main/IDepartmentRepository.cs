using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Interface
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<DepartmentGetDto>> GetAllAsync();
        Task<DepartmentGetDto?> GetByIdAsync(int id);
        Task<DepartmentGetDto> AddAsync(DepartmentDto dto);
        Task<DepartmentGetDto?> UpdateAsync(int id, DepartmentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
