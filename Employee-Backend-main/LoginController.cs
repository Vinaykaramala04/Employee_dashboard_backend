using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class LoginController : ControllerBase
  {
    private readonly LoginService _loginService;

    public LoginController(LoginService loginService)
    {
      _loginService = loginService;
    }

    // 🔑 Change password endpoint
    [HttpPost("change-password")]
    [Authorize] // user must be logged in
    public async Task<IActionResult> ChangePassword(int employeeId, string oldPassword, string newPassword)
    {
      var success = await _loginService.ChangePasswordAsync(employeeId, oldPassword, newPassword);
      if (!success)
        return BadRequest("Invalid current password or employee not found.");

      return Ok("Password updated successfully.");
    }
  }
}
