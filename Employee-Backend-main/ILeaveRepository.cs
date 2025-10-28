using EmployeeManagementSystem.DTO;

namespace EmployeeManagementSystem.Interfaces
{
  public interface ILeaveRepository
  {
    Task<IEnumerable<LeaveDto>> GetAllAsync();
    Task<IEnumerable<LeaveDto>> GetByEmployeeIdAsync(int employeeId);
    Task<LeaveDto?> GetByIdAsync(int id);
    Task<LeaveDto> AddAsync(LeaveDto dto);
    Task<LeaveDto?> UpdateAsync(int id, LeaveDto dto);
    Task<LeaveDto?> UpdateStatusAsync(int leaveId, string status, int approverId);
    Task<bool> DeleteAsync(int id);

    Task<IEnumerable<LeaveDto>> GetByDateAsync(DateTime date, int? employeeId = null);
  }
}
