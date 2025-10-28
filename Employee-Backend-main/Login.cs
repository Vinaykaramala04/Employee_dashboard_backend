using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    public class Login
    {
        [Key]
        public int LoginId { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        // Foreign key to Employee
        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; } = null!;


        // Foreign key to Roles table
        public int? RoleId { get; set; }
        public Role Role { get; set; }
    }
}