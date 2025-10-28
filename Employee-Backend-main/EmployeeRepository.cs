using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.DTO;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ContextClass _context;

        public EmployeeRepository(ContextClass context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeGetDto>> GetAllAsync()
        {
            return await _context.Employees
                .Select(e => new EmployeeGetDto
                {
                    EmployeeId = e.EmployeeId,
                    Name = e.Name,
                    Email = e.Email,
                    Phone = e.Phone,
                    Salary = e.Salary,
                    DateOfJoining = e.DateOfJoining,
                    AvailabilityStatus = e.AvailabilityStatus,
                    DepartmentId = e.DepartmentId,
                    RoleId = e.RoleId,
                    ProfileImagePath = e.ProfileImagePath,
                    IsActive = e.IsActive
                })
                .ToListAsync();
        }

        public async Task<EmployeeGetDto?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeGetDto
                {
                    EmployeeId = e.EmployeeId,
                    Name = e.Name,
                    Email = e.Email,
                    Phone = e.Phone,
                    Salary = e.Salary,
                    DateOfJoining = e.DateOfJoining,
                    AvailabilityStatus = e.AvailabilityStatus,
                    DepartmentId = e.DepartmentId,
                    RoleId = e.RoleId,
                    ProfileImagePath = e.ProfileImagePath,
                    IsActive = e.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EmployeeGetDto> AddAsync(EmployeeDto dto)
        {

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary,
                DateOfJoining = dto.DateOfJoining,
                AvailabilityStatus = dto.AvailabilityStatus,
                DepartmentId = dto.DepartmentId,
                RoleId = dto.RoleId,
                ProfileImagePath = dto.ProfileImagePath,
                IsActive = dto.IsActive
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return new EmployeeGetDto
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                DateOfJoining = employee.DateOfJoining,
                AvailabilityStatus = employee.AvailabilityStatus,
                DepartmentId = employee.DepartmentId,
                RoleId = employee.RoleId,
                ProfileImagePath = employee.ProfileImagePath,
                IsActive = employee.IsActive
            };
        }

        public async Task<EmployeeGetDto?> UpdateAsync(int id, EmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.Salary = dto.Salary;
            employee.DateOfJoining = dto.DateOfJoining;
            employee.AvailabilityStatus = dto.AvailabilityStatus;
            employee.DepartmentId = dto.DepartmentId;
            employee.RoleId = dto.RoleId;
            employee.ProfileImagePath = dto.ProfileImagePath;
            employee.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return new EmployeeGetDto
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                DateOfJoining = employee.DateOfJoining,
                AvailabilityStatus = employee.AvailabilityStatus,
                DepartmentId = employee.DepartmentId,
                RoleId = employee.RoleId,
                ProfileImagePath = employee.ProfileImagePath,
                IsActive = employee.IsActive
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }


    public async Task<EmployeeGetDto?> ApproveEmployeeAsync(int id, int approvedById)
    {
      var employee = await _context.Employees.FindAsync(id);
      if (employee == null) return null;

      employee.ApprovalStatus = "Approved";
      employee.ApprovedById = approvedById;
      employee.ApprovedDate = DateTime.UtcNow;

      // ✅ Automatically create Login entry
      var login = new Login
      {
        EmployeeId = employee.EmployeeId,
        Email = employee.Email,
        PasswordHash = "changeme", // default or temporary password
        RoleId = employee.RoleId ?? 4 // fallback to Developer if null
      };
      _context.Logins.Add(login);

      await _context.SaveChangesAsync();

      return new EmployeeGetDto
      {
        EmployeeId = employee.EmployeeId,
        Name = employee.Name,
        Email = employee.Email,
        Phone = employee.Phone,
        Salary = employee.Salary,
        DateOfJoining = employee.DateOfJoining,
        AvailabilityStatus = employee.AvailabilityStatus,
        DepartmentId = employee.DepartmentId,
        RoleId = employee.RoleId,
        ProfileImagePath = employee.ProfileImagePath,
        IsActive = employee.IsActive,
        ApprovalStatus = employee.ApprovalStatus
      };
    }

  }
}
