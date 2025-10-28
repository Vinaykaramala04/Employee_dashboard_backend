using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Payroll
    {

        [Key]
        public int PayrollId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [MaxLength(7)]
        public string Month { get; set; } = ""; 

        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }


        // Pending, Processed, Paid
        [MaxLength(50)]
        public string Status { get; set; } = "Processed"; 

        public bool IsActive { get; set; } = true;

        // NEW: Approval tracking
        public int? ApprovedById { get; set; }
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
