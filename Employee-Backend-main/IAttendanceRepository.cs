using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<IEnumerable<AttendanceGetDto>> GetAllAsync();
        Task<AttendanceGetDto?> GetByIdAsync(int id);
        Task<Attendance?> AddAsync(AttendanceDto dto);
        Task<Attendance?> UpdateAsync(int id, AttendanceDto dto);
        Task<bool> DeleteAsync(int id);

    // 👇 Fix return type here
    Task<IEnumerable<AttendanceGetDto>> GetByDateAsync(DateTime date, int? employeeId = null);

  }
}
