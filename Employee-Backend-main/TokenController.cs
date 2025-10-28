using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Interface;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class TokenController : ControllerBase
  {
    private readonly IToken _tokenService;

    public TokenController(IToken tokenService)
    {
      _tokenService = tokenService;
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
      if (!ModelState.IsValid)
        return BadRequest(ModelState);

      var token = await _tokenService.AuthenticateAsync(loginDto.Email, loginDto.Password);

      if (token == null)
        return Unauthorized("Invalid email or password");

      return Ok(new { Token = token });
    }

  }
}
