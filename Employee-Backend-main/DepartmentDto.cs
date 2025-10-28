namespace EmployeeManagementSystem.DTO
{
  public class DepartmentDto
  {
    public string Name { get; set; } = "";
    public int? ManagerId { get; set; }
    public string? IconPath { get; set; }
    public bool IsActive { get; set; } = true;

    // File upload
    public IFormFile? IconFile { get; set; }
  }


  public class DepartmentGetDto
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public int? ManagerId { get; set; }
        public string? IconPath { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
