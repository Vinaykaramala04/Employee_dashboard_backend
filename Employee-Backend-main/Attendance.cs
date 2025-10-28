using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Attendance
    {

        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Present"; 

        public bool IsActive { get; set; } = true;


        // NEW: If HR/Admin overrides attendance
        public int? ApprovedById { get; set; }
        public Employee? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

    }
}
