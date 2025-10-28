namespace EmployeeManagementSystem.DTO
{
    public class ProjectDto
    {

        public string ProjectName { get; set; } = "";
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = "Ongoing";
    // Accept file from request
    public IFormFile? Thumbnail { get; set; }

    // Store file path in DB (hidden in Swagger)
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ThumbnailPath { get; set; }
    public int DepartmentId { get; set; }
        public bool IsActive { get; set; } = true;
    }


    public class ProjectGetDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = "";
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = "Ongoing";
        public string? ThumbnailPath { get; set; }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = "";

        public bool IsActive { get; set; }

        public int? CreatedById { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool IsApproved { get; set; }

        // Optional: list of assigned employees
        public List<int> AssignedEmployeeIds { get; set; } = new();
    }
}
