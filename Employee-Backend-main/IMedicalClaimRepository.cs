using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IMedicalClaimRepository
    {
        Task<IEnumerable<MedicalClaimGetDto>> GetAllAsync();
        Task<MedicalClaimGetDto?> GetByIdAsync(int id);
        Task<MedicalClaimGetDto> AddAsync(MedicalClaimDto dto);
        Task<MedicalClaimGetDto?> UpdateAsync(int id, MedicalClaimDto dto);
        Task<bool> DeleteAsync(int id);

    Task<MedicalClaimGetDto?> ApproveClaimAsync(int claimId, int approverId, bool isApproved);

  }

}
