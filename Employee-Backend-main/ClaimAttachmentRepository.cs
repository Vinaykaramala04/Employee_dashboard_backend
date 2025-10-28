using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class ClaimAttachmentRepository : IClaimAttachmentRepository
    {
        private readonly ContextClass _context;

        public ClaimAttachmentRepository(ContextClass context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClaimAttachment>> GetAllAsync()
        {
            return await _context.ClaimAttachments
                .Include(ca => ca.MedicalClaim)
                .ToListAsync();
        }

        public async Task<ClaimAttachment?> GetByIdAsync(int id)
        {
            return await _context.ClaimAttachments
                .Include(ca => ca.MedicalClaim)
                .FirstOrDefaultAsync(ca => ca.AttachmentId == id);
        }

    public async Task<ClaimAttachment> AddAsync(ClaimAttachmentDto dto)
    {
      var attachment = new ClaimAttachment
      {
        ClaimId = dto.ClaimId,
        FilePath = dto.FilePath ?? ""  
      };

      _context.ClaimAttachments.Add(attachment);
      await _context.SaveChangesAsync();
      return attachment;
    }


    public async Task<ClaimAttachment?> UpdateAsync(int id, ClaimAttachmentDto dto)
    {
      var attachment = await _context.ClaimAttachments.FindAsync(id);
      if (attachment == null) return null;

      attachment.ClaimId = dto.ClaimId;

      if (!string.IsNullOrEmpty(dto.FilePath))
        attachment.FilePath = dto.FilePath;

      await _context.SaveChangesAsync();
      return attachment;
    }


    public async Task<bool> DeleteAsync(int id)
        {
            var attachment = await _context.ClaimAttachments.FindAsync(id);
            if (attachment == null) return false;

            _context.ClaimAttachments.Remove(attachment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
