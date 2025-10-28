using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [ForeignKey("Employee")]
        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }


       
        [MaxLength]
        public string? IconPath { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Employee>? Employees { get; set; } = new List<Employee>();
        public ICollection<Project>? Projects { get; set; } = new List<Project>();

    }
}
