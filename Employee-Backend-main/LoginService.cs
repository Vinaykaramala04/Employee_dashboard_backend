using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
  public class LoginService
  {
    private readonly ILoginRepository _loginRepository;

    public LoginService(ILoginRepository loginRepository)
    {
      _loginRepository = loginRepository;
    }

    public async Task<Login?> GetByEmailAsync(string email)
    {
      return await _loginRepository.GetByEmailAsync(email);
    }

    public async Task<Login> AddAsync(int employeeId, string email, string password, int roleId)
    {
      var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

      var login = new Login
      {
        EmployeeId = employeeId,
        Email = email,
        PasswordHash = hashedPassword,
        RoleId = roleId
      };

      return await _loginRepository.AddAsync(login);
    }

    public async Task<bool> ChangePasswordAsync(int employeeId, string oldPassword, string newPassword)
    {
      return await _loginRepository.ChangePasswordAsync(employeeId, oldPassword, newPassword);
    }
  }
}
