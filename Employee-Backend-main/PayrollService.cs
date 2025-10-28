using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class PayrollService
    {
        private readonly IPayrollRepository _payrollRepo;

        public PayrollService(IPayrollRepository payrollRepo)
        {
            _payrollRepo = payrollRepo;
        }
    public async Task<IEnumerable<PayrollGetDto>> GetAllPayrollsAsync()
        => await _payrollRepo.GetAllAsync();

    public async Task<PayrollGetDto?> GetPayrollByIdAsync(int id)
        => await _payrollRepo.GetByIdAsync(id);

    public async Task<Payroll> AddPayrollAsync(PayrollDto payrollDto)
        => await _payrollRepo.AddAsync(payrollDto);

    public async Task<Payroll?> UpdatePayrollAsync(int id, PayrollDto payrollDto)
        => await _payrollRepo.UpdateAsync(id, payrollDto);

    public async Task<bool> DeletePayrollAsync(int id)
        => await _payrollRepo.DeleteAsync(id);

    // Add to PayrollService (keep existing methods unchanged)
    public async Task<IEnumerable<PayrollSearchDto>> SearchPayrollsAsync(string? searchTerm, string? status, string? role)
        => await _payrollRepo.SearchAsync(searchTerm, status, role);

    // Add this method
    public async Task<PayrollGetDto?> ApprovePayrollAsync(int payrollId, int approverId, bool isApproved)
        => await _payrollRepo.ApprovePayrollAsync(payrollId, approverId, isApproved);
  }

}
