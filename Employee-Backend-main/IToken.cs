using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Interfaces
{
  public interface IToken
  {
    Task<string?> AuthenticateAsync(string email, string password); // returns JWT string
    string GenerateToken(Login login);
  }
}
