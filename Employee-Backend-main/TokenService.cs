using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeManagementSystem.Services
{
  public class TokenService : IToken
  {
    private readonly ILoginRepository _loginRepository;
    private readonly IConfiguration _configuration;

    public TokenService(ILoginRepository loginRepository, IConfiguration configuration)
    {
      _loginRepository = loginRepository;
      _configuration = configuration;
    }

    public async Task<string?> AuthenticateAsync(string email, string password)
    {
      // ✅ Use repository to get user by email
      var login = await _loginRepository.GetByEmailAsync(email);

      // If user not found or password mismatch → fail
      if (login == null || login.PasswordHash != password)
        return null;

      return GenerateToken(login);
    }

    public string GenerateToken(Login login)
    {
      var claims = new[]
      {
                new Claim(ClaimTypes.NameIdentifier, login.EmployeeId.ToString()),
                new Claim(ClaimTypes.Email, login.Email),
                new Claim(ClaimTypes.Role, login.Role?.RoleName ?? "Employee"),
                new Claim("EmployeeId", login.EmployeeId.ToString())

            };

      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
      var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
          issuer: _configuration["Jwt:Issuer"],
          audience: _configuration["Jwt:Audience"],
          claims: claims,
          expires: DateTime.UtcNow.AddHours(1),
          signingCredentials: creds);

      return new JwtSecurityTokenHandler().WriteToken(token);
    }
  }
}
