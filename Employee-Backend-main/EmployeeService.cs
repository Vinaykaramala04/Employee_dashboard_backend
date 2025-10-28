using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo;

        public EmployeeService(IEmployeeRepository employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public async Task<IEnumerable<EmployeeGetDto>> GetAllEmployeesAsync()
        {
            return await _employeeRepo.GetAllAsync();
        }

        public async Task<EmployeeGetDto?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepo.GetByIdAsync(id);
        }

        public async Task<EmployeeGetDto> AddEmployeeAsync(EmployeeDto employeedto)
        {
            return await _employeeRepo.AddAsync(employeedto);
        }

        public async Task<EmployeeGetDto?> UpdateEmployeeAsync(int id, EmployeeDto employeedto)
        {
            return await _employeeRepo.UpdateAsync(id, employeedto);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepo.DeleteAsync(id);
        }


    public async Task<EmployeeGetDto?> ApproveEmployeeAsync(int id, int approvedById)
    {
      return await _employeeRepo.ApproveEmployeeAsync(id, approvedById);
    }

  }

}
