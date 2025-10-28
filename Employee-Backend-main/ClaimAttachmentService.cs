using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class ClaimAttachmentService
    {
        private readonly IClaimAttachmentRepository _repo;

        public ClaimAttachmentService(IClaimAttachmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ClaimAttachment>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<ClaimAttachment?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task<ClaimAttachment> AddAsync(ClaimAttachmentDto dto) => await _repo.AddAsync(dto);
        public async Task<ClaimAttachment?> UpdateAsync(int id, ClaimAttachmentDto dto) => await _repo.UpdateAsync(id, dto);
        public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}
