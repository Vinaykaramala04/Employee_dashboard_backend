using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class authfix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                table: "Leaves",
                keyColumn: "LeaveId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Leaves",
                keyColumn: "LeaveId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Leaves",
                keyColumn: "LeaveId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Leaves",
                keyColumn: "LeaveId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Leaves",
                keyColumn: "LeaveId",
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

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Projects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedById",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Projects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Projects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "Payrolls",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Payrolls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "MedicalClaims",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "MedicalClaims",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "Leaves",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Leaves",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ApprovalStatus",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "Attendances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Attendances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ApprovedById",
                table: "Projects",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CreatedById",
                table: "Projects",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_ApprovedById",
                table: "Payrolls",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_ApprovedById",
                table: "MedicalClaims",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_ApprovedById",
                table: "Leaves",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ApprovedById",
                table: "Employees",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_ApprovedById",
                table: "Attendances",
                column: "ApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Employees_ApprovedById",
                table: "Attendances",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Employees_ApprovedById",
                table: "Employees",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_Employees_ApprovedById",
                table: "Leaves",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalClaims_Employees_ApprovedById",
                table: "MedicalClaims",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payrolls_Employees_ApprovedById",
                table: "Payrolls",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Employees_ApprovedById",
                table: "Projects",
                column: "ApprovedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Employees_CreatedById",
                table: "Projects",
                column: "CreatedById",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Employees_ApprovedById",
                table: "Attendances");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Employees_ApprovedById",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_Employees_ApprovedById",
                table: "Leaves");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalClaims_Employees_ApprovedById",
                table: "MedicalClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_Payrolls_Employees_ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Employees_ApprovedById",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Employees_CreatedById",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ApprovedById",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_CreatedById",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_MedicalClaims_ApprovedById",
                table: "MedicalClaims");

            migrationBuilder.DropIndex(
                name: "IX_Leaves_ApprovedById",
                table: "Leaves");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ApprovedById",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_ApprovedById",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "MedicalClaims");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "MedicalClaims");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Attendances");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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
                columns: new[] { "EmployeeId", "AvailabilityStatus", "DateOfJoining", "DepartmentId", "Email", "IsActive", "Name", "Phone", "ProfileImagePath", "RoleId", "Salary" },
                values: new object[,]
                {
                    { 1, "Available", new DateTime(2022, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "john@example.com", true, "John Doe", "1234567890", null, 1, 50000 },
                    { 2, "Available", new DateTime(2023, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "jane@example.com", true, "Jane Smith", "9876543210", null, 2, 40000 },
                    { 3, "Available", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "david@example.com", true, "David Wilson", "5555555555", null, 4, 60000 },
                    { 4, "Available", new DateTime(2002, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "emily@example.com", true, "Emily Johnson", "4444444444", null, 5, 45000 },
                    { 5, "Available", new DateTime(2024, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "michael@example.com", true, "Michael Brown", "3333333333", null, 3, 70000 }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "DepartmentId", "Description", "EndDate", "IsActive", "ProjectName", "StartDate", "Status", "ThumbnailPath" },
                values: new object[,]
                {
                    { 1, 1, null, null, true, "HRMS", new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", null },
                    { 2, 2, null, null, true, "Finance Tracker", new DateTime(2000, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", null },
                    { 3, 3, null, null, true, "ERP System", new DateTime(2023, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", null },
                    { 4, 4, null, null, true, "Sales CRM", new DateTime(2008, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", null },
                    { 5, 5, null, null, true, "Support Ticketing", new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ongoing", null }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "AttendanceId", "CheckIn", "CheckOut", "Date", "EmployeeId", "IsActive", "Status" },
                values: new object[,]
                {
                    { 1, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "Present" },
                    { 2, new TimeSpan(0, 9, 30, 0, 0), new TimeSpan(0, 17, 15, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "Present" },
                    { 3, null, null, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "Absent" },
                    { 4, new TimeSpan(0, 10, 0, 0, 0), null, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "Leave" },
                    { 5, new TimeSpan(0, 9, 15, 0, 0), new TimeSpan(0, 17, 5, 0, 0), new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Present" }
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
                table: "Leaves",
                columns: new[] { "LeaveId", "EmployeeId", "EndDate", "IsActive", "Reason", "StartDate", "Status", "Type" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "Sick" },
                    { 2, 2, new DateTime(2025, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "Casual" },
                    { 3, 3, new DateTime(2025, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rejected", "Annual" },
                    { 4, 4, new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2025, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "Sick" },
                    { 5, 5, new DateTime(2025, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "Casual" }
                });

            migrationBuilder.InsertData(
                table: "MedicalClaims",
                columns: new[] { "ClaimId", "Amount", "ClaimType", "Date", "EmployeeId", "IsActive", "Status" },
                values: new object[,]
                {
                    { 1, 5000m, "Hospitalization", new DateTime(2023, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "Approved" },
                    { 2, 1200m, "Pharmacy", new DateTime(2002, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "Pending" },
                    { 3, 2000m, "Checkup", new DateTime(2022, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "Rejected" },
                    { 4, 15000m, "Surgery", new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "Approved" },
                    { 5, 800m, "Pharmacy", new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "Payrolls",
                columns: new[] { "PayrollId", "BaseSalary", "Deductions", "EmployeeId", "IsActive", "Month", "NetSalary", "Status" },
                values: new object[,]
                {
                    { 1, 50000m, 2000m, 1, true, "2025-05", 48000m, "Paid" },
                    { 2, 40000m, 1000m, 2, true, "2025-05", 39000m, "Paid" },
                    { 3, 60000m, 3000m, 3, true, "2025-05", 57000m, "Processed" },
                    { 4, 45000m, 500m, 4, true, "2025-05", 44500m, "Processed" },
                    { 5, 70000m, 4000m, 5, true, "2025-05", 66000m, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "ClaimAttachments",
                columns: new[] { "AttachmentId", "ClaimId", "FilePath" },
                values: new object[,]
                {
                    { 1, 1, "files/claim1.pdf" },
                    { 2, 2, "files/claim2.pdf" },
                    { 3, 3, "files/claim3.pdf" },
                    { 4, 4, "files/claim4.pdf" },
                    { 5, 5, "files/claim5.pdf" }
                });
        }
    }
}
