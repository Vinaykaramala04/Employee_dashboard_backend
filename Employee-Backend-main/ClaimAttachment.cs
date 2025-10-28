using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class ClaimAttachment
    {

        [Key]
        public int AttachmentId { get; set; }

        [Required, MaxLength(200)]
        public string FilePath { get; set; } = "";

        [Required]
        public int ClaimId { get; set; }
        public MedicalClaim? MedicalClaim { get; set; } = null!;
    }
}

