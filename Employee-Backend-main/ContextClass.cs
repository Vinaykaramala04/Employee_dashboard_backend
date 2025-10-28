using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Data
{
    public class ContextClass : DbContext
    {
        public ContextClass(DbContextOptions<ContextClass> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<MedicalClaim> MedicalClaims { get; set; }
        public DbSet<ClaimAttachment> ClaimAttachments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }


        public DbSet<Login> Logins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department → Manager (self reference)
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // EmployeeProject (junction table)
            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId);

            //Prevent cascade deletes for Department and Role
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Role)
                .WithMany(r => r.Employees)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClaimAttachment>()
    .HasOne(ca => ca.MedicalClaim)
    .WithMany(mc => mc.Attachments)
    .HasForeignKey(ca => ca.ClaimId);

            modelBuilder.Entity<Login>()
    .HasOne(l => l.Role)
    .WithMany()
    .HasForeignKey(l => l.RoleId)
    .OnDelete(DeleteBehavior.Restrict);




            // Employee → Approval
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Project → CreatedBy & ApprovedBy
            modelBuilder.Entity<Project>()
                .HasOne(p => p.CreatedBy)
                .WithMany()
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.ApprovedBy)
                .WithMany()
                .HasForeignKey(p => p.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Leave → Approval
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.ApprovedBy)
                .WithMany()
                .HasForeignKey(l => l.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // MedicalClaim → Approval
            modelBuilder.Entity<MedicalClaim>()
                .HasOne(mc => mc.ApprovedBy)
                .WithMany()
                .HasForeignKey(mc => mc.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Attendance → Approval
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.ApprovedBy)
                .WithMany()
                .HasForeignKey(a => a.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Payroll → Approval
            modelBuilder.Entity<Payroll>()
                .HasOne(p => p.ApprovedBy)
                .WithMany()
                .HasForeignKey(p => p.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);


            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Manager" },
                new Role { RoleId = 3, RoleName = "HR" },
                new Role { RoleId = 4, RoleName = "Developer" },
                new Role { RoleId = 5, RoleName = "Tester" }
            );

            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "HR", ManagerId = null },
                new Department { DepartmentId = 2, Name = "Finance", ManagerId = null },
                new Department { DepartmentId = 3, Name = "IT", ManagerId = null },
                new Department { DepartmentId = 4, Name = "Sales", ManagerId = null },
                new Department { DepartmentId = 5, Name = "Support", ManagerId = null }
            );

            // Seed Employees
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, Name = "John Doe", Email = "john@example.com", Phone = "1234567890", Salary = 50000, DateOfJoining = new DateTime(2022, 5, 1), DepartmentId = 1, RoleId = 1, ProfileImagePath = "images/profileimages/john.jpg" },
                new Employee { EmployeeId = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "9876543210", Salary = 40000, DateOfJoining = new DateTime(2023, 6, 6), DepartmentId = 2, RoleId = 2, ProfileImagePath = "images/profileimages/jane.jpg" },
                new Employee { EmployeeId = 3, Name = "David Wilson", Email = "david@example.com", Phone = "5555555555", Salary = 60000, DateOfJoining = new DateTime(2000, 1, 1), DepartmentId = 3, RoleId = 4, ProfileImagePath = "images/profileimages/david.jpg" },
                new Employee { EmployeeId = 4, Name = "Emily Johnson", Email = "emily@example.com", Phone = "4444444444", Salary = 45000, DateOfJoining = new DateTime(2002, 7, 7), DepartmentId = 4, RoleId = 5, ProfileImagePath = "images/profileimages/emily.jpg" },
                new Employee { EmployeeId = 5, Name = "Michael Brown", Email = "michael@example.com", Phone = "3333333333", Salary = 70000, DateOfJoining = new DateTime(2024, 5, 5), DepartmentId = 5, RoleId = 3, ProfileImagePath = "images/profileimages/michael.jpg" }
            );

            // Seed Projects
            modelBuilder.Entity<Project>().HasData(
                new Project { ProjectId = 1, ProjectName = "HRMS", DepartmentId = 1, StartDate = new DateTime(2024, 8, 15), ThumbnailPath = "images/projectimages/hrms.png" },
                new Project { ProjectId = 2, ProjectName = "Finance Tracker", DepartmentId = 2, StartDate = new DateTime(2000, 9, 15), ThumbnailPath = "images/projectimages/finance.png" },
                new Project { ProjectId = 3, ProjectName = "ERP System", DepartmentId = 3, StartDate = new DateTime(2023, 6, 11), ThumbnailPath = "images/projectimages/erp.png" },
                new Project { ProjectId = 4, ProjectName = "Sales CRM", DepartmentId = 4, StartDate = new DateTime(2008, 8, 1), ThumbnailPath = "images/projectimages/sales.png" },
                new Project { ProjectId = 5, ProjectName = "Support Ticketing", DepartmentId = 5, StartDate = new DateTime(2025, 8, 15), ThumbnailPath = "images/projectimages/support.png" }
            );

            // Seed EmployeeProjects
            modelBuilder.Entity<EmployeeProject>().HasData(
                new EmployeeProject { EmployeeProjectId = 1, EmployeeId = 1, ProjectId = 1, RoleInProject = "Lead" },
                new EmployeeProject { EmployeeProjectId = 2, EmployeeId = 2, ProjectId = 2, RoleInProject = "Finance Analyst" },
                new EmployeeProject { EmployeeProjectId = 3, EmployeeId = 3, ProjectId = 3, RoleInProject = "Developer" },
                new EmployeeProject { EmployeeProjectId = 4, EmployeeId = 4, ProjectId = 4, RoleInProject = "Tester" },
                new EmployeeProject { EmployeeProjectId = 5, EmployeeId = 5, ProjectId = 5, RoleInProject = "Support Engineer" }
            );

            // Seed ClaimAttachments
            modelBuilder.Entity<ClaimAttachment>().HasData(
                new ClaimAttachment { AttachmentId = 1, ClaimId = 1, FilePath = "images/claimimages/claim1.pdf" },
                new ClaimAttachment { AttachmentId = 2, ClaimId = 2, FilePath = "images/claimimages/claim2.pdf" },
                new ClaimAttachment { AttachmentId = 3, ClaimId = 3, FilePath = "images/claimimages/claim3.pdf" },
                new ClaimAttachment { AttachmentId = 4, ClaimId = 4, FilePath = "images/claimimages/claim4.pdf" },
                new ClaimAttachment { AttachmentId = 5, ClaimId = 5, FilePath = "images/claimimages/claim5.pdf" }
            );

            // Seed Attendance
            modelBuilder.Entity<Attendance>().HasData(
                new Attendance { AttendanceId = 1, EmployeeId = 1, Date = new DateTime(2025, 7, 20), CheckIn = new TimeSpan(9, 0, 0), CheckOut = new TimeSpan(17, 0, 0), Status = "Present" },
                new Attendance { AttendanceId = 2, EmployeeId = 2, Date = new DateTime(2025, 7, 20), CheckIn = new TimeSpan(9, 30, 0), CheckOut = new TimeSpan(17, 15, 0), Status = "Present" },
                new Attendance { AttendanceId = 3, EmployeeId = 3, Date = new DateTime(2025, 7, 20), Status = "Absent" },
                new Attendance { AttendanceId = 4, EmployeeId = 4, Date = new DateTime(2025, 7, 20), CheckIn = new TimeSpan(10, 0, 0), Status = "Leave" },
                new Attendance { AttendanceId = 5, EmployeeId = 5, Date = new DateTime(2025, 7, 20), CheckIn = new TimeSpan(9, 15, 0), CheckOut = new TimeSpan(17, 5, 0), Status = "Present" }
            );

            // Seed MedicalClaims
            modelBuilder.Entity<MedicalClaim>().HasData(
                new MedicalClaim { ClaimId = 1, EmployeeId = 1, ClaimType = "Hospitalization", Amount = 5000, Date = new DateTime(2023, 7, 10), Status = "Approved" },
                new MedicalClaim { ClaimId = 2, EmployeeId = 2, ClaimType = "Pharmacy", Amount = 1200, Date = new DateTime(2002, 5, 20), Status = "Pending" },
                new MedicalClaim { ClaimId = 3, EmployeeId = 3, ClaimType = "Checkup", Amount = 2000, Date = new DateTime(2022, 9, 25), Status = "Rejected" },
                new MedicalClaim { ClaimId = 4, EmployeeId = 4, ClaimType = "Surgery", Amount = 15000, Date = new DateTime(2023, 8, 20), Status = "Approved" },
                new MedicalClaim { ClaimId = 5, EmployeeId = 5, ClaimType = "Pharmacy", Amount = 800, Date = new DateTime(2024, 7, 20), Status = "Pending" }
            );

            // Seed Payroll
            modelBuilder.Entity<Payroll>().HasData(
                new Payroll { PayrollId = 1, EmployeeId = 1, Month = "2025-05", BaseSalary = 50000, Deductions = 2000, NetSalary = 48000, Status = "Paid" },
                new Payroll { PayrollId = 2, EmployeeId = 2, Month = "2025-05", BaseSalary = 40000, Deductions = 1000, NetSalary = 39000, Status = "Paid" },
                new Payroll { PayrollId = 3, EmployeeId = 3, Month = "2025-05", BaseSalary = 60000, Deductions = 3000, NetSalary = 57000, Status = "Processed" },
                new Payroll { PayrollId = 4, EmployeeId = 4, Month = "2025-05", BaseSalary = 45000, Deductions = 500, NetSalary = 44500, Status = "Processed" },
                new Payroll { PayrollId = 5, EmployeeId = 5, Month = "2025-05", BaseSalary = 70000, Deductions = 4000, NetSalary = 66000, Status = "Pending" }
            );




        }
    }
}
