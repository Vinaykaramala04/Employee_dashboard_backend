using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interface;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ContextClass _context;

        public DepartmentRepository(ContextClass context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentGetDto>> GetAllAsync()
        {
            return await _context.Departments
        .Select(d => new DepartmentGetDto
        {
            DepartmentId = d.DepartmentId,
            Name = d.Name,
            ManagerId = d.ManagerId,
            IconPath = d.IconPath,
            IsActive = d.IsActive
        }).ToListAsync();
        }

        public async Task<DepartmentGetDto?> GetByIdAsync(int id)
        {

            return await _context.Departments
                .Where(d => d.DepartmentId == id)
                .Select(d => new DepartmentGetDto
                {
                    DepartmentId = d.DepartmentId,
                    Name = d.Name,
                    ManagerId = d.ManagerId,
                    IconPath = d.IconPath,
                    IsActive = d.IsActive
                }).FirstOrDefaultAsync();
        }

        public async Task<DepartmentGetDto> AddAsync(DepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                ManagerId = dto.ManagerId,
                IconPath = dto.IconPath,
                IsActive = dto.IsActive
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Map to GET DTO
            return new DepartmentGetDto
            {
                DepartmentId = department.DepartmentId,
                Name = department.Name,
                ManagerId = department.ManagerId,
                IconPath = department.IconPath,
                IsActive = department.IsActive
            };
        }


        public async Task<DepartmentGetDto?> UpdateAsync(int id, DepartmentDto dto)
        {
            var existing = await _context.Departments.FindAsync(id);
            if (existing == null) return null;

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;
            existing.IconPath = dto.IconPath;
            existing.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            // Map updated entity to GET DTO
            return new DepartmentGetDto
            {
                DepartmentId = existing.DepartmentId,
                Name = existing.Name,
                ManagerId = existing.ManagerId,
                IconPath = existing.IconPath,
                IsActive = existing.IsActive
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return false;

            // Soft delete
            department.IsActive = false;
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
