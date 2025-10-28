using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly ContextClass _context;

        public AttendanceRepository(ContextClass context)
        {
            _context = context;
        }


        public async Task<IEnumerable<AttendanceGetDto>> GetAllAsync()
        {
            return await _context.Attendances
        .Select(a => new AttendanceGetDto
        {
            AttendanceId = a.AttendanceId,
            EmployeeId = a.EmployeeId,
            Date = a.Date,
            CheckIn = a.CheckIn,
            CheckOut = a.CheckOut,
            Status = a.Status,
            IsActive = a.IsActive,
            ApprovedById = a.ApprovedById,
            ApprovedDate = a.ApprovedDate
        }).ToListAsync();
        }



    public async Task<IEnumerable<AttendanceGetDto>> GetByDateAsync(DateTime date, int? employeeId = null)
    {
      var query = _context.Attendances
          .Include(a => a.Employee).ThenInclude(e => e.Role)
          .Where(a => a.Date.Date == date.Date);

      if (employeeId.HasValue)
      {
        query = query.Where(a => a.EmployeeId == employeeId.Value);
      }

      return await query.Select(a => new AttendanceGetDto
      {
        AttendanceId = a.AttendanceId,
        EmployeeId = a.EmployeeId,
        Date = a.Date,
        CheckIn = a.CheckIn,
        CheckOut = a.CheckOut,
        Status = a.Status,
        IsActive = a.IsActive,
        ApprovedById = a.ApprovedById,
        ApprovedDate = a.ApprovedDate,
        Employee = a.Employee == null ? null : new EmployeeInfoDto
        {
          EmployeeId = a.Employee.EmployeeId,
          Name = a.Employee.Name,
          Email = a.Employee.Email,
          Role = a.Employee.Role.RoleName
        }
      }).ToListAsync();
    }

    public async Task<AttendanceGetDto?> GetByIdAsync(int id)
        {

            return await _context.Attendances
                .Where(a => a.AttendanceId == id)
                .Select(a => new AttendanceGetDto
                {
                    AttendanceId = a.AttendanceId,
                    EmployeeId = a.EmployeeId,
                    Date = a.Date,
                    CheckIn = a.CheckIn,
                    CheckOut = a.CheckOut,
                    Status = a.Status,
                    IsActive = a.IsActive,
                    ApprovedById = a.ApprovedById,
                    ApprovedDate = a.ApprovedDate
                }).FirstOrDefaultAsync();
        }

        public async Task<Attendance> AddAsync(AttendanceDto dto)
        {
            var attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                Status = dto.Status,
                IsActive = dto.IsActive
            };

            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            return attendance;
        }

       
        public async Task<Attendance?> UpdateAsync(int id, AttendanceDto dto)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null) return null;

            attendance.EmployeeId = dto.EmployeeId;
            attendance.Date = dto.Date;
            attendance.CheckIn = dto.CheckIn;
            attendance.CheckOut = dto.CheckOut;
            attendance.Status = dto.Status;
            attendance.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return attendance;
        }

    
        public async Task<bool> DeleteAsync(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null) return false;

            attendance.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
