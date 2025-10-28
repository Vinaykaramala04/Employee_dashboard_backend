namespace EmployeeManagementSystem.DTO
{
    public class PayrollDto
    {
        public int EmployeeId { get; set; }
        public string Month { get; set; } = "";  // "YYYY-MM"
        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = "Processed";
        public bool IsActive { get; set; } = true;
    }

    public class PayrollGetDto
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }   // Just the ID, not full Employee
        public string Month { get; set; } = "";
        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = "Processed";
        public bool IsActive { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }

  public class PayrollSearchDto
  {
    public int PayrollId { get; set; }
    public int EmployeeId { get; set; }
    public string Month { get; set; } = "";
    public decimal BaseSalary { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; set; }
    public string Status { get; set; } = "Processed";
    public bool IsActive { get; set; }
    public int? ApprovedById { get; set; }
    public DateTime? ApprovedDate { get; set; }

    // Additional search fields
    public string EmployeeName { get; set; } = "";
    public string EmployeeEmail { get; set; } = "";
    public string EmployeeRole { get; set; } = "";
  }
}
