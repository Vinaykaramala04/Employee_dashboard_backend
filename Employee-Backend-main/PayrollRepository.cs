using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly ContextClass _context;

        public PayrollRepository(ContextClass context)
        {
            _context = context;
        }


        public async Task<IEnumerable<PayrollGetDto>> GetAllAsync()
        {
            return await _context.Payrolls
                .Select(p => new PayrollGetDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeId = p.EmployeeId,
                    Month = p.Month,
                    BaseSalary = p.BaseSalary,
                    Deductions = p.Deductions,
                    NetSalary = p.NetSalary,
                    Status = p.Status,
                    IsActive = p.IsActive,
                    ApprovedById = p.ApprovedById,
                    ApprovedDate = p.ApprovedDate
                })
                .ToListAsync();
        }

        public async Task<PayrollGetDto?> GetByIdAsync(int id)
        {
            return await _context.Payrolls
                .Where(p => p.PayrollId == id)
                .Select(p => new PayrollGetDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeId = p.EmployeeId,
                    Month = p.Month,
                    BaseSalary = p.BaseSalary,
                    Deductions = p.Deductions,
                    NetSalary = p.NetSalary,
                    Status = p.Status,
                    IsActive = p.IsActive,
                    ApprovedById = p.ApprovedById,
                    ApprovedDate = p.ApprovedDate
                })
                .FirstOrDefaultAsync();
        }



        public async Task<Payroll> AddAsync(PayrollDto dto)
        {
            var payroll = new Payroll
            {
                EmployeeId = dto.EmployeeId,
                Month = dto.Month,
                BaseSalary = dto.BaseSalary,
                Deductions = dto.Deductions,
                NetSalary = dto.NetSalary,
                Status = dto.Status,
                IsActive = dto.IsActive
            };

            _context.Payrolls.Add(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

    
        public async Task<Payroll?> UpdateAsync(int id, PayrollDto dto)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null) return null;

            payroll.EmployeeId = dto.EmployeeId;
            payroll.Month = dto.Month;
            payroll.BaseSalary = dto.BaseSalary;
            payroll.Deductions = dto.Deductions;
            payroll.NetSalary = dto.NetSalary;
            payroll.Status = dto.Status;
            payroll.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return payroll;
        }

     
        public async Task<bool> DeleteAsync(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null) return false;

            payroll.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }



    // Add to PayrollRepository
    public async Task<IEnumerable<PayrollSearchDto>> SearchAsync(string? searchTerm, string? status, string? role)
    {
      var query = _context.Payrolls
          .Include(p => p.Employee)
          .ThenInclude(e => e.Role)
          .AsQueryable();

      // Apply filters
      if (!string.IsNullOrEmpty(status))
        query = query.Where(p => p.Status.ToLower().Contains(status.ToLower()));

      if (!string.IsNullOrEmpty(role))
        query = query.Where(p => p.Employee.Role.RoleName.ToLower().Contains(role.ToLower()));

      if (!string.IsNullOrEmpty(searchTerm))
      {
        var term = searchTerm.ToLower();
        query = query.Where(p =>
            p.Employee.Name.ToLower().Contains(term) ||
            p.Employee.Email.ToLower().Contains(term) ||
            p.Month.ToLower().Contains(term) ||
            p.Status.ToLower().Contains(term)
        );
      }

      return await query.Select(p => new PayrollSearchDto
      {
        PayrollId = p.PayrollId,
        EmployeeId = p.EmployeeId,
        Month = p.Month,
        BaseSalary = p.BaseSalary,
        Deductions = p.Deductions,
        NetSalary = p.NetSalary,
        Status = p.Status,
        IsActive = p.IsActive,
        ApprovedById = p.ApprovedById,
        ApprovedDate = p.ApprovedDate,
        EmployeeName = p.Employee.Name,
        EmployeeEmail = p.Employee.Email,
        EmployeeRole = p.Employee.Role.RoleName
      }).ToListAsync();
    }

    // Add this method to your PayrollRepository class

    public async Task<PayrollGetDto?> ApprovePayrollAsync(int payrollId, int approverId, bool isApproved)
    {
      var payroll = await _context.Payrolls
          .FirstOrDefaultAsync(p => p.PayrollId == payrollId);

      if (payroll == null) return null;

      // Get approver role to determine next status
      var approver = await _context.Employees
          .Include(e => e.Role)
          .FirstOrDefaultAsync(e => e.EmployeeId == approverId);

      if (approver == null) return null;

      string approverRole = approver.Role.RoleName;

      // In PayrollRepository.ApprovePayrollAsync method
      if (isApproved)
      {
        if (approverRole == "Manager")
          payroll.Status = "PendingAdmin"; // Manager approval sends to Admin
        else if (approverRole == "Admin")
          payroll.Status = "Approved"; // Admin approval completes the process
      }
      else
      {
        // Approval - move to next stage
        switch (payroll.Status)
        {
          case "PendingManager":
            if (approverRole == "Manager")
              payroll.Status = "PendingAdmin";
            break;
          case "PendingAdmin":
            if (approverRole == "Admin")
              payroll.Status = "Approved";
            break;
        }
      }

      payroll.ApprovedById = approverId;
      payroll.ApprovedDate = DateTime.UtcNow;

      await _context.SaveChangesAsync();

      return new PayrollGetDto
      {
        PayrollId = payroll.PayrollId,
        EmployeeId = payroll.EmployeeId,
        Month = payroll.Month,
        BaseSalary = payroll.BaseSalary,
        Deductions = payroll.Deductions,
        NetSalary = payroll.NetSalary,
        Status = payroll.Status,
        IsActive = payroll.IsActive,
        ApprovedById = payroll.ApprovedById,
        ApprovedDate = payroll.ApprovedDate
      };
    }

  }
}
