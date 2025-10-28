public class LeaveDto
{
  public int LeaveId { get; set; }
  public int EmployeeId { get; set; }
  public string Type { get; set; }
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
  public string Reason { get; set; }
  public string Status { get; set; }
  public bool IsActive { get; set; }

  // The applicant
  public EmployeeInfoDto? Employee { get; set; }

  // The approver
  public EmployeeInfoDto? ApprovedBy { get; set; }
  public DateTime? ApprovedDate { get; set; }
}

public class EmployeeInfoDto
{
  public int EmployeeId { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
}
