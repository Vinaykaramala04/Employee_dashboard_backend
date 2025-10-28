using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Interface;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ContextClass _context;

        public ProjectRepository(ContextClass context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ProjectGetDto>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Department)
                .Include(p => p.EmployeeProjects)
                .Select(p => new ProjectGetDto
                {
                    ProjectId = p.ProjectId,
                    ProjectName = p.ProjectName,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status,
                    ThumbnailPath = p.ThumbnailPath,
                    DepartmentId = p.DepartmentId,
                    DepartmentName = p.Department.Name,
                    IsActive = p.IsActive,
                    CreatedById = p.CreatedById,
                    ApprovedById = p.ApprovedById,
                    ApprovedDate = p.ApprovedDate,
                    IsApproved = p.IsApproved,
                    AssignedEmployeeIds = p.EmployeeProjects.Select(ep => ep.EmployeeId).ToList()
                })
                .ToListAsync();
        }

        public async Task<ProjectGetDto?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Department)
                .Include(p => p.EmployeeProjects)
                .Where(p => p.ProjectId == id)
                .Select(p => new ProjectGetDto
                {
                    ProjectId = p.ProjectId,
                    ProjectName = p.ProjectName,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status,
                    ThumbnailPath = p.ThumbnailPath,
                    DepartmentId = p.DepartmentId,
                    DepartmentName = p.Department.Name,
                    IsActive = p.IsActive,
                    CreatedById = p.CreatedById,
                    ApprovedById = p.ApprovedById,
                    ApprovedDate = p.ApprovedDate,
                    IsApproved = p.IsApproved,
                    AssignedEmployeeIds = p.EmployeeProjects.Select(ep => ep.EmployeeId).ToList()
                })
                .FirstOrDefaultAsync();
        }



        public async Task<Project> AddAsync(ProjectDto dto)
        {
            var project = new Project
            {
                ProjectName = dto.ProjectName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status,
                ThumbnailPath = dto.ThumbnailPath,
                DepartmentId = dto.DepartmentId,
                IsActive = dto.IsActive
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

    
        public async Task<Project?> UpdateAsync(int id, ProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return null;

            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.Status = dto.Status;
            project.ThumbnailPath = dto.ThumbnailPath;
            project.DepartmentId = dto.DepartmentId;
            project.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return project;
        }

      
        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            project.IsActive = false; // Soft delete
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
