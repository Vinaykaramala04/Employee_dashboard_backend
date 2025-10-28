using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IClaimAttachmentRepository
    {
        Task<IEnumerable<ClaimAttachment>> GetAllAsync();
        Task<ClaimAttachment?> GetByIdAsync(int id);
        Task<ClaimAttachment> AddAsync(ClaimAttachmentDto dto);
        Task<ClaimAttachment?> UpdateAsync(int id, ClaimAttachmentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
