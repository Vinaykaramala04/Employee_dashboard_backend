using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }

        [Required,EmailAddress,MaxLength(100)]
        public string Email { get; set; }

        [Required, MaxLength(15)]
        public string Phone { get; set; }

        [Required ,MaxLength(50)]
        public int Salary { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime DateOfJoining { get; set; }
        [MaxLength(200)]
        public string? ProfileImagePath { get; set; }

        public string AvailabilityStatus { get; set; } = "Available";

        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        [ForeignKey("Role")]
        public int? RoleId { get; set; }
        public Role? Role { get; set; }

        public string ApprovalStatus { get; set; } = "Pending";
        // Possible values: Pending → ManagerApproved → AdminApproved → Rejected

        public int? ApprovedById { get; set; }
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }


        //navigations
        public ICollection<Leave>? Leaves { get; set; } = new List<Leave>();
        public ICollection<MedicalClaim>? Claims { get; set; } = new List<MedicalClaim>();

        public ICollection <Attendance>? Attendances { get; set; } = new List<Attendance>();
        public ICollection<Payroll>? Payrolls { get; set; } = new List<Payroll>();
        public ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

    }
}
