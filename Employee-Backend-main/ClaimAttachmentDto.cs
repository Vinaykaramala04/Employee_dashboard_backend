namespace EmployeeManagementSystem.DTO
{
    public class ClaimAttachmentDto
    {
        public int ClaimId { get; set; }

    // File upload
    public IFormFile? File { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public string? FilePath { get; set; }
    }
}
