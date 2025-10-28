using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class MedicalClaimRepository : IMedicalClaimRepository
    {
        private readonly ContextClass _context;

        public MedicalClaimRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<MedicalClaimGetDto>> GetAllAsync()
        {
            return await _context.MedicalClaims
                .Select(mc => new MedicalClaimGetDto
                {
                    ClaimId = mc.ClaimId,
                    EmployeeId = mc.EmployeeId,
                    ClaimType = mc.ClaimType,
                    Amount = mc.Amount,
                    Date = mc.Date,
                    Status = mc.Status,
                    IsActive = mc.IsActive,
                    ApprovedById = mc.ApprovedById,
                    ApprovedDate = mc.ApprovedDate
                })
                .ToListAsync();
        }

        public async Task<MedicalClaimGetDto?> GetByIdAsync(int id)
        {
            return await _context.MedicalClaims
                .Where(mc => mc.ClaimId == id)
                .Select(mc => new MedicalClaimGetDto
                {
                    ClaimId = mc.ClaimId,
                    EmployeeId = mc.EmployeeId,
                    ClaimType = mc.ClaimType,
                    Amount = mc.Amount,
                    Date = mc.Date,
                    Status = mc.Status,
                    IsActive = mc.IsActive,
                    ApprovedById = mc.ApprovedById,
                    ApprovedDate = mc.ApprovedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MedicalClaimGetDto> AddAsync(MedicalClaimDto dto)
        {
            var claim = new MedicalClaim
            {
                EmployeeId = dto.EmployeeId,
                ClaimType = dto.ClaimType,
                Amount = dto.Amount,
                Date = dto.Date,
                Status = dto.Status,
                IsActive = dto.IsActive
            };

            _context.MedicalClaims.Add(claim);
            await _context.SaveChangesAsync();

            return new MedicalClaimGetDto
            {
                ClaimId = claim.ClaimId,
                EmployeeId = claim.EmployeeId,
                ClaimType = claim.ClaimType,
                Amount = claim.Amount,
                Date = claim.Date,
                Status = claim.Status,
                IsActive = claim.IsActive,
                ApprovedById = claim.ApprovedById,
                ApprovedDate = claim.ApprovedDate
            };
        }

        public async Task<MedicalClaimGetDto?> UpdateAsync(int id, MedicalClaimDto dto)
        {
            var claim = await _context.MedicalClaims.FindAsync(id);
            if (claim == null) return null;

            claim.EmployeeId = dto.EmployeeId;
            claim.ClaimType = dto.ClaimType;
            claim.Amount = dto.Amount;
            claim.Date = dto.Date;
            claim.Status = dto.Status;
            claim.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return new MedicalClaimGetDto
            {
                ClaimId = claim.ClaimId,
                EmployeeId = claim.EmployeeId,
                ClaimType = claim.ClaimType,
                Amount = claim.Amount,
                Date = claim.Date,
                Status = claim.Status,
                IsActive = claim.IsActive,
                ApprovedById = claim.ApprovedById,
                ApprovedDate = claim.ApprovedDate
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var claim = await _context.MedicalClaims.FindAsync(id);
            if (claim == null) return false;

            // Soft delete
            claim.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

    public async Task<MedicalClaimGetDto?> ApproveClaimAsync(int claimId, int approverId, bool isApproved)
    {
      var claim = await _context.MedicalClaims
          .Include(mc => mc.Employee)
          .ThenInclude(e => e.Role)
          .FirstOrDefaultAsync(mc => mc.ClaimId == claimId);

      if (claim == null) return null;

      var approver = await _context.Employees
          .Include(e => e.Role)
          .FirstOrDefaultAsync(e => e.EmployeeId == approverId);

      if (approver == null) return null;

      string approverRole = approver.Role.RoleName;
      string submitterRole = claim.Employee.Role.RoleName;

      if (!isApproved)
      {
        claim.Status = "Rejected";
        claim.ApprovedById = approverId;
        claim.ApprovedDate = DateTime.UtcNow;
      }
      else
      {
        if (submitterRole == "Employee")
        {
          if (approverRole == "HR")
            claim.Status = "Pending Manager Approval";
          else if (approverRole == "Manager")
            claim.Status = "Pending Admin Approval";
          else if (approverRole == "Admin")
            claim.Status = "Approved";
        }
        else if (submitterRole == "HR")
        {
          if (approverRole == "Manager")
            claim.Status = "Pending Admin Approval";
          else if (approverRole == "Admin")
            claim.Status = "Approved";
        }
        else if (submitterRole == "Manager")
        {
          if (approverRole == "Admin")
            claim.Status = "Approved";
        }
        else if (submitterRole == "Admin")
        {
          claim.Status = "Approved";
        }

        claim.ApprovedById = approverId;
        claim.ApprovedDate = DateTime.UtcNow;
      }

      await _context.SaveChangesAsync();

      return new MedicalClaimGetDto
      {
        ClaimId = claim.ClaimId,
        EmployeeId = claim.EmployeeId,
        ClaimType = claim.ClaimType,
        Amount = claim.Amount,
        Date = claim.Date,
        Status = claim.Status,
        IsActive = claim.IsActive,
        ApprovedById = claim.ApprovedById,
        ApprovedDate = claim.ApprovedDate
      };
    }

  }
}
