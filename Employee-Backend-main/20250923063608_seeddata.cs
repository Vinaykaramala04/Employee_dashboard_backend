using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class seeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DepartmentId", "IconPath", "IsActive", "ManagerId", "Name" },
                values: new object[,]
                {
                    { 1, null, true, null, "HR" },
                    { 2, null, true, null, "Finance" },
                    { 3, null, true, null, "IT" },
                    { 4, null, true, null, "Sales" },
                    { 5, null, true, null, "Support" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "IsActive", "RoleName" },
                values: new object[,]
                {
                    { 1, true, "Admin" },
                    { 2, true, "Manager" },
                    { 3, true, "HR" },
                    { 4, true, "Developer" },
                    { 5, true, "Tester" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "ApprovalStatus", "ApprovedById", "ApprovedDate", "AvailabilityStatus", "DateOfJoining", "DepartmentId", "Email", "IsActive", "Name", "Phone", "ProfileImagePath", "RoleId", "Salary" },
                values: new object[,]
                {
                    { 1, "Pending", null, null, "Available", new DateTime(2022, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "john@example.com", true, "John Doe", "1234567890", "images/profileimages/john.jpg", 1, 50000 },
                    { 2, "Pending", null, null, "Available", new DateTime(2023, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "jane@example.com", true, "Jane Smith", "9876543210", "images/profileimages/jane.jpg", 2, 40000 },
                    { 3, "Pending", null, null, "Available", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "david@example.com", true, "David Wilson", "5555555555", "images/profileimages/david.jpg", 4, 60000 },
                    { 4, "Pending", null, null, "Available", new DateTime(2002, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "emily@example.com", true, "Emily Johnson", "4444444444", "images/profileimages/emily.jpg", 5, 45000 },
                    { 5, "Pending", null, null, "Available", new DateTime(2024, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "michael@example.com", true, "Michael Brown", "3333333333", "images/profileimages/michael.jpg", 3, 70000 }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "ApprovedById", "ApprovedDate", "CreatedById", "CreatedDate", "DepartmentId", "Description", "EndDate", "IsActive", "IsApproved", "ProjectName", "StartDate", "Status", "ThumbnailPath" },
                values: new object[,]
                {
                    { 1, null, null, null, new DateTime(2025, 9, 23, 12, 6, 7, 301, DateTimeKind.Local).AddTicks(7485), 1, null, null, true, false, "HRMS", new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", "images/projectimages/hrms.png" },
                    { 2, null, null, null, new DateTime(2025, 9, 23, 12, 6, 7, 302, DateTimeKind.Local).AddTicks(9266), 2, null, null, true, false, "Finance Tracker", new DateTime(2000, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", "images/projectimages/finance.png" },
                    { 3, null, null, null, new DateTime(2025, 9, 23, 12, 6, 7, 302, DateTimeKind.Local).AddTicks(9286), 3, null, null, true, false, "ERP System", new DateTime(2023, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", "images/projectimages/erp.png" },
                    { 4, null, null, null, new DateTime(2025, 9, 23, 12, 6, 7, 302, DateTimeKind.Local).AddTicks(9287), 4, null, null, true, false, "Sales CRM", new DateTime(2008, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", "images/projectimages/sales.png" },
                    { 5, null, null, null, new DateTime(2025, 9, 23, 12, 6, 7, 302, DateTimeKind.Local).AddTicks(9289), 5, null, null, true, false, "Support Ticketing", new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", "images/projectimages/support.png" }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "AttendanceId", "ApprovedById", "ApprovedDate", "CheckIn", "CheckOut", "Date", "EmployeeId", "IsActive", "Status" },
                values: new object[,]
                {
                    { 1, null, null, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "Present" },
                    { 2, null, null, new TimeSpan(0, 9, 30, 0, 0), new TimeSpan(0, 17, 15, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "Present" },
                    { 3, null, null, null, null, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "Absent" },
                    { 4, null, null, new TimeSpan(0, 10, 0, 0, 0), null, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "Leave" },
                    { 5, null, null, new TimeSpan(0, 9, 15, 0, 0), new TimeSpan(0, 17, 5, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Present" }
                });

            migrationBuilder.InsertData(
                table: "EmployeeProjects",
                columns: new[] { "EmployeeProjectId", "EmployeeId", "ProjectId", "RoleInProject" },
                values: new object[,]
                {
                    { 1, 1, 1, "Lead" },
                    { 2, 2, 2, "Finance Analyst" },
                    { 3, 3, 3, "Developer" },
                    { 4, 4, 4, "Tester" },
                    { 5, 5, 5, "Support Engineer" }
                });

            migrationBuilder.InsertData(
                table: "MedicalClaims",
                columns: new[] { "ClaimId", "Amount", "ApprovedById", "ApprovedDate", "ClaimType", "Date", "EmployeeId", "IsActive", "Status" },
                values: new object[,]
                {
                    { 1, 5000m, null, null, "Hospitalization", new DateTime(2023, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "Approved" },
                    { 2, 1200m, null, null, "Pharmacy", new DateTime(2002, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "Pending" },
                    { 3, 2000m, null, null, "Checkup", new DateTime(2022, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "Rejected" },
                    { 4, 15000m, null, null, "Surgery", new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "Approved" },
                    { 5, 800m, null, null, "Pharmacy", new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "Payrolls",
                columns: new[] { "PayrollId", "ApprovedById", "ApprovedDate", "BaseSalary", "Deductions", "EmployeeId", "IsActive", "Month", "NetSalary", "Status" },
                values: new object[,]
                {
                    { 1, null, null, 50000m, 2000m, 1, true, "2025-05", 48000m, "Paid" },
                    { 2, null, null, 40000m, 1000m, 2, true, "2025-05", 39000m, "Paid" },
                    { 3, null, null, 60000m, 3000m, 3, true, "2025-05", 57000m, "Processed" },
                    { 4, null, null, 45000m, 500m, 4, true, "2025-05", 44500m, "Processed" },
                    { 5, null, null, 70000m, 4000m, 5, true, "2025-05", 66000m, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "ClaimAttachments",
                columns: new[] { "AttachmentId", "ClaimId", "FilePath" },
                values: new object[,]
                {
                    { 1, 1, "images/claimimages/claim1.pdf" },
                    { 2, 2, "images/claimimages/claim2.pdf" },
                    { 3, 3, "images/claimimages/claim3.pdf" },
                    { 4, 4, "images/claimimages/claim4.pdf" },
                    { 5, 5, "images/claimimages/claim5.pdf" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "AttendanceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "AttendanceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "AttendanceId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "AttendanceId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "AttendanceId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ClaimAttachments",
                keyColumn: "AttachmentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ClaimAttachments",
                keyColumn: "AttachmentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ClaimAttachments",
                keyColumn: "AttachmentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ClaimAttachments",
                keyColumn: "AttachmentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ClaimAttachments",
                keyColumn: "AttachmentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "EmployeeProjects",
                keyColumn: "EmployeeProjectId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EmployeeProjects",
                keyColumn: "EmployeeProjectId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EmployeeProjects",
                keyColumn: "EmployeeProjectId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EmployeeProjects",
                keyColumn: "EmployeeProjectId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "EmployeeProjects",
                keyColumn: "EmployeeProjectId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Payrolls",
                keyColumn: "PayrollId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payrolls",
                keyColumn: "PayrollId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Payrolls",
                keyColumn: "PayrollId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payrolls",
                keyColumn: "PayrollId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Payrolls",
                keyColumn: "PayrollId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MedicalClaims",
                keyColumn: "ClaimId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MedicalClaims",
                keyColumn: "ClaimId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MedicalClaims",
                keyColumn: "ClaimId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MedicalClaims",
                keyColumn: "ClaimId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MedicalClaims",
                keyColumn: "ClaimId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 5);
        }
    }
}
