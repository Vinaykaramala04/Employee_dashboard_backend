using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class AttendanceService
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceService(IAttendanceRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AttendanceGetDto>> GetAllAttendancesAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<AttendanceGetDto?> GetAttendanceByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Attendance> AddAttendanceAsync(AttendanceDto dto)
        {
            return await _repo.AddAsync(dto);
        }

        public async Task<Attendance?> UpdateAttendanceAsync(int id, AttendanceDto dto)
        {
            return await _repo.UpdateAsync(id, dto);
        }

        public async Task<bool> DeleteAttendanceAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
