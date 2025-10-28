using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interface;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class DepartmentService
    {
        private readonly IDepartmentRepository _repo;

        public DepartmentService(IDepartmentRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<DepartmentGetDto>> GetAllAsync() => _repo.GetAllAsync();
        public Task<DepartmentGetDto?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<DepartmentGetDto> AddAsync(DepartmentDto dto) => _repo.AddAsync(dto);
        public Task<DepartmentGetDto?> UpdateAsync(int id, DepartmentDto dto) => _repo.UpdateAsync(id, dto);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
