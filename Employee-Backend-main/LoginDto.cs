namespace EmployeeManagementSystem.DTOs
{
  // DTOs
  public class RegisterLoginDto
  {
    public int EmployeeId { get; set; }
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
  }

  public class ApproveEmployeeDto
  {
    public int EmployeeId { get; set; }
    public int ApproverId { get; set; }
    public string ApproverRole { get; set; } = "";
  }

  public class LoginDto
  {
    public string Email { get; set; }
    public string Password { get; set; }
  }

  public class ChangePasswordDto
  {
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
  }
}
