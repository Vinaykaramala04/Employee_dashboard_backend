namespace EmployeeManagementSystem.DTO
{
    public class MedicalClaimDto
    {
        public int EmployeeId { get; set; }
        public string ClaimType { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Pending";
        public bool IsActive { get; set; } = true;
    }


    public class MedicalClaimGetDto
    {
        public int ClaimId { get; set; }
        public int EmployeeId { get; set; }
        public string ClaimType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Pending";
        public bool IsActive { get; set; } = true;

        // optional: track approvals without bringing full Employee entity
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
