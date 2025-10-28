using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    AttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckIn = table.Column<TimeSpan>(type: "time", nullable: true),
                    CheckOut = table.Column<TimeSpan>(type: "time", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.AttendanceId);
                });

            migrationBuilder.CreateTable(
                name: "ClaimAttachments",
                columns: table => new
                {
                    AttachmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClaimAttachments", x => x.AttachmentId);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    IconPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Salary = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DateOfJoining = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProfileImagePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AvailabilityStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Employees_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThumbnailPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectId);
                    table.ForeignKey(
                        name: "FK_Projects_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Leaves",
                columns: table => new
                {
                    LeaveId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leaves", x => x.LeaveId);
                    table.ForeignKey(
                        name: "FK_Leaves_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MedicalClaims",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalClaims", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_MedicalClaims_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payrolls",
                columns: table => new
                {
                    PayrollId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    BaseSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payrolls", x => x.PayrollId);
                    table.ForeignKey(
                        name: "FK_Payrolls_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeProjects",
                columns: table => new
                {
                    EmployeeProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    RoleInProject = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeProjects", x => x.EmployeeProjectId);
                    table.ForeignKey(
                        name: "FK_EmployeeProjects_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeProjects_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "ProjectId",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_EmployeeId",
                table: "Attendances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimAttachments_ClaimId",
                table: "ClaimAttachments",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ManagerId",
                table: "Departments",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeProjects_EmployeeId",
                table: "EmployeeProjects",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeProjects_ProjectId",
                table: "EmployeeProjects",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_RoleId",
                table: "Employees",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_EmployeeId",
                table: "Leaves",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_EmployeeId",
                table: "MedicalClaims",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmployeeId",
                table: "Payrolls",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_DepartmentId",
                table: "Projects",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Employees_EmployeeId",
                table: "Attendances",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClaimAttachments_MedicalClaims_ClaimId",
                table: "ClaimAttachments",
                column: "ClaimId",
                principalTable: "MedicalClaims",
                principalColumn: "ClaimId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employees_ManagerId",
                table: "Departments",
                column: "ManagerId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Employees_ManagerId",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "ClaimAttachments");

            migrationBuilder.DropTable(
                name: "EmployeeProjects");

            migrationBuilder.DropTable(
                name: "Leaves");

            migrationBuilder.DropTable(
                name: "Payrolls");

            migrationBuilder.DropTable(
                name: "MedicalClaims");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
