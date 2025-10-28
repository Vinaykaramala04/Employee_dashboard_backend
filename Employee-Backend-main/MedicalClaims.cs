using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class MedicalClaim
    {

        [Key]
        public int ClaimId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string ClaimType { get; set; } = "";  // Hospitalization, Pharmacy

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }


        // Pending, Approved, Rejected
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; 

        public bool IsActive { get; set; } = true;

    
        public ICollection<ClaimAttachment> Attachments { get; set; } = new List<ClaimAttachment>();

        // NEW: Approval tracking
        public int? ApprovedById { get; set; }
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
