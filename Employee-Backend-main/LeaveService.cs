using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;

namespace EmployeeManagementSystem.Services
{
  public class LeaveService
  {
    private readonly ILeaveRepository _repo;

    public LeaveService(ILeaveRepository repo)
    {
      _repo = repo;
    }

    public async Task<IEnumerable<LeaveDto>> GetAllLeavesAsync()
    {
      return await _repo.GetAllAsync();
    }

    public async Task<IEnumerable<LeaveDto>> GetLeavesByEmployeeIdAsync(int employeeId)
    {
      return await _repo.GetByEmployeeIdAsync(employeeId);
    }

    public async Task<LeaveDto?> GetLeaveByIdAsync(int id)
    {
      return await _repo.GetByIdAsync(id);
    }

    public async Task<LeaveDto> AddLeaveAsync(LeaveDto dto)
    {
      return await _repo.AddAsync(dto);
    }

    public async Task<LeaveDto?> UpdateLeaveAsync(int id, LeaveDto dto)
    {
      return await _repo.UpdateAsync(id, dto);
    }

    public async Task<LeaveDto?> ApproveLeaveAsync(int leaveId, int approverId)
    {
      return await _repo.UpdateStatusAsync(leaveId, "Approved", approverId);
    }

    public async Task<LeaveDto?> RejectLeaveAsync(int leaveId, int approverId)
    {
      return await _repo.UpdateStatusAsync(leaveId, "Rejected", approverId);
    }

    public async Task<bool> DeleteLeaveAsync(int id)
    {
      return await _repo.DeleteAsync(id);
    }
  }
}
