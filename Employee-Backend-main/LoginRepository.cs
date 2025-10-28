using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
  public class LoginRepository : ILoginRepository
  {
    private readonly ContextClass _context;

    public LoginRepository(ContextClass context)
    {
      _context = context;
    }

    public async Task<Login?> GetByEmailAsync(string email)
    {
      return await _context.Logins
          .Include(l => l.Role)
          .FirstOrDefaultAsync(l => l.Email == email);
    }

    public async Task<Login> AddAsync(Login login)
    {
      _context.Logins.Add(login);
      await _context.SaveChangesAsync();
      return login;
    }

    public async Task<bool> ChangePasswordAsync(int employeeId, string oldPassword, string newPassword)
    {
      var login = await _context.Logins.FirstOrDefaultAsync(l => l.EmployeeId == employeeId);
      if (login == null) return false;

      // ✅ Plain text check
      if (login.PasswordHash != oldPassword)
        return false;

      // ✅ Save new password directly
      login.PasswordHash = newPassword;
      await _context.SaveChangesAsync();
      return true;
    }
  }
}
