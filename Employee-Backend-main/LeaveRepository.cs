using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
  public class LeaveRepository : ILeaveRepository
  {
    private readonly ContextClass _context;

    public LeaveRepository(ContextClass context)
    {
      _context = context;
    }

    public async Task<IEnumerable<LeaveDto>> GetAllAsync()
    {
      return await _context.Leaves
          .Include(l => l.Employee)
            .ThenInclude(e => e.Role)
          .Include(l => l.ApprovedBy)
            .ThenInclude(a => a.Role)
          .Select(l => MapToDto(l))
          .ToListAsync();
    }

    public async Task<IEnumerable<LeaveDto>> GetByEmployeeIdAsync(int employeeId)
    {
      return await _context.Leaves
          .Include(l => l.Employee)
            .ThenInclude(e => e.Role)
          .Include(l => l.ApprovedBy)
            .ThenInclude(a => a.Role)
          .Where(l => l.EmployeeId == employeeId)
          .Select(l => MapToDto(l))
          .ToListAsync();
    }
    public async Task<IEnumerable<LeaveDto>> GetByDateAsync(DateTime date, int? employeeId = null)
    {
      var query = _context.Leaves
          .Include(l => l.Employee).ThenInclude(e => e.Role)
          .Include(l => l.ApprovedBy).ThenInclude(a => a.Role)
          .Where(l => l.StartDate.Date <= date.Date && l.EndDate.Date >= date.Date);

      if (employeeId.HasValue)
      {
        query = query.Where(l => l.EmployeeId == employeeId.Value);
      }

      return await query
          .Select(l => MapToDto(l))
          .ToListAsync();
    }


    public async Task<LeaveDto?> GetByIdAsync(int id)
    {
      var leave = await _context.Leaves
          .Include(l => l.Employee)
            .ThenInclude(e => e.Role)
          .Include(l => l.ApprovedBy)
            .ThenInclude(a => a.Role)
          .FirstOrDefaultAsync(l => l.LeaveId == id);

      return leave == null ? null : MapToDto(leave);
    }

    public async Task<LeaveDto> AddAsync(LeaveDto dto)
    {
      var leave = new Leave
      {
        EmployeeId = dto.EmployeeId,
        Type = dto.Type,
        StartDate = dto.StartDate,
        EndDate = dto.EndDate,
        Reason = dto.Reason,
        Status = dto.Status,
        IsActive = dto.IsActive
      };

      _context.Leaves.Add(leave);
      await _context.SaveChangesAsync();

      // re-fetch with employee info
      return await GetByIdAsync(leave.LeaveId) ?? MapToDto(leave);
    }

    public async Task<LeaveDto?> UpdateAsync(int id, LeaveDto dto)
    {
      var leave = await _context.Leaves.FindAsync(id);
      if (leave == null) return null;

      leave.Type = dto.Type;
      leave.StartDate = dto.StartDate;
      leave.EndDate = dto.EndDate;
      leave.Reason = dto.Reason;
      leave.Status = dto.Status;
      leave.IsActive = dto.IsActive;

      await _context.SaveChangesAsync();
      return await GetByIdAsync(id);
    }

    public async Task<LeaveDto?> UpdateStatusAsync(int leaveId, string status, int approverId)
    {
      var leave = await _context.Leaves.FindAsync(leaveId);
      if (leave == null) return null;

      leave.Status = status;
      leave.ApprovedById = approverId;
      leave.ApprovedDate = DateTime.UtcNow;

      await _context.SaveChangesAsync();
      return await GetByIdAsync(leaveId);
    }

    public async Task<bool> DeleteAsync(int id)
    {
      var leave = await _context.Leaves.FindAsync(id);
      if (leave == null) return false;

      leave.IsActive = false; // soft delete
      await _context.SaveChangesAsync();
      return true;
    }

    private static LeaveDto MapToDto(Leave leave)
    {
      return new LeaveDto
      {
        LeaveId = leave.LeaveId,
        EmployeeId = leave.EmployeeId,
        Type = leave.Type,
        StartDate = leave.StartDate,
        EndDate = leave.EndDate,
        Reason = leave.Reason,
        Status = leave.Status,
        IsActive = leave.IsActive,
        ApprovedDate = leave.ApprovedDate,
        Employee = leave.Employee == null ? null : new EmployeeInfoDto
        {
          EmployeeId = leave.Employee.EmployeeId,
          Name = leave.Employee.Name,
          Email = leave.Employee.Email,
          Role = leave.Employee.Role?.RoleName // null-safe
        },
        ApprovedBy = leave.ApprovedBy == null ? null : new EmployeeInfoDto
        {
          EmployeeId = leave.ApprovedBy.EmployeeId,
          Name = leave.ApprovedBy.Name,
          Email = leave.ApprovedBy.Email,
          Role = leave.ApprovedBy.Role?.RoleName // null-safe
        }
      };
    }
  }
}
