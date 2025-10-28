using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class MedicalClaimService
    {
        private readonly IMedicalClaimRepository _repo;

        public MedicalClaimService(IMedicalClaimRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<MedicalClaimGetDto>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<MedicalClaimGetDto?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task<MedicalClaimGetDto> AddAsync(MedicalClaimDto dto) => await _repo.AddAsync(dto);
        public async Task<MedicalClaimGetDto?> UpdateAsync(int id, MedicalClaimDto dto) => await _repo.UpdateAsync(id, dto);
        public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }

}
