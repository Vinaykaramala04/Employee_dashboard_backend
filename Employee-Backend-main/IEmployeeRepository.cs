using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeGetDto>> GetAllAsync();
        Task<EmployeeGetDto?> GetByIdAsync(int id);
        Task<EmployeeGetDto> AddAsync(EmployeeDto employee);
        Task<EmployeeGetDto?> UpdateAsync(int id, EmployeeDto employee);
        Task<bool> DeleteAsync(int id);

    Task<EmployeeGetDto?> ApproveEmployeeAsync(int id, int approvedById);

  }

}
