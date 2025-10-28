namespace EmployeeManagementSystem.DTO
{
    public class AttendanceDto
    {
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public string Status { get; set; } = "Present"; // Present, Absent, Leave
        public bool IsActive { get; set; } = true;
    }

    public class AttendanceGetDto
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public string Status { get; set; } = "Present";
        public bool IsActive { get; set; } = true;
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }

    public EmployeeInfoDto? Employee { get; set; }
  }


}


