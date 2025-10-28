using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Leave
    {

        [Key]
        public int LeaveId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Type { get; set; } = "";  // Sick, Casual, Annual

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [MaxLength(200)]
        public string? Reason { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public bool IsActive { get; set; } = true;

        // NEW: Approval tracking
        public int? ApprovedById { get; set; }   // FK → Employee (Manager/Admin/HR)
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

    }
}
