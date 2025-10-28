using EmployeeManagementSystem.Models;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Interfaces
{
  public interface ILoginRepository
  {
    Task<Login?> GetByEmailAsync(string email);
    Task<Login> AddAsync(Login login);
    Task<bool> ChangePasswordAsync(int employeeId, string oldPassword, string newPassword);
  }
}
