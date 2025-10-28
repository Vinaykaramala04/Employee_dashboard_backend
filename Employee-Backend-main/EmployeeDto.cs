namespace EmployeeManagementSystem.DTO
{
  public class EmployeeDto
  {
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public int Salary { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
    public int DepartmentId { get; set; }
    public int? RoleId { get; set; }

    // File upload
    public IFormFile? ProfileImage { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public string? ProfileImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    // Approval flow
    public string ApprovalStatus { get; set; } = "Pending";
  }

  public class EmployeeGetDto
  {
    public int EmployeeId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public decimal Salary { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
    public int? DepartmentId { get; set; }
    public int? RoleId { get; set; }
    public string? ProfileImagePath { get; set; }
    public bool IsActive { get; set; } = true;

    public string ApprovalStatus { get; set; } = "Pending";
  }
}
