using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeProject
    {

        [Key]
        public int EmployeeProjectId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [Required]
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        [MaxLength(50)]
        public string RoleInProject { get; set; } = "";
    }
}
