using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Project
    {


        [Key]
        public int ProjectId { get; set; }

        [Required, MaxLength(100)]
        public string ProjectName { get; set; } = "";

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Ongoing"; 

        [MaxLength(200)]
        public string? ThumbnailPath { get; set; }  

        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public bool IsActive { get; set; } = true;


        public int? CreatedById { get; set; }
        public Employee? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } 

        public int? ApprovedById { get; set; }   // Admin approval required
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public bool IsApproved { get; set; } = false;


        public ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

    }
}
