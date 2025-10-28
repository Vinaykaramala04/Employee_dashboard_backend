using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
  public interface IPayrollRepository
  {
    Task<IEnumerable<PayrollGetDto>> GetAllAsync();
    Task<PayrollGetDto?> GetByIdAsync(int id);
    Task<Payroll> AddAsync(PayrollDto payrollDto);
    Task<Payroll?> UpdateAsync(int id, PayrollDto payrollDto);
    Task<bool> DeleteAsync(int id);
    Task<PayrollGetDto?> ApprovePayrollAsync(int payrollId, int approverId, bool isApproved); // Add this method

    // Add to IPayrollRepository (keep existing methods unchanged)
    Task<IEnumerable<PayrollSearchDto>> SearchAsync(string? searchTerm, string? status, string? role);
  }

}
