using ApiBack.Domain.Entities;
using ApiBack.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace ApiBack.Controllers.LoginController
{
  [ApiController]
  [Route("api/[controller]")]
  public class LoginController : ControllerBase
  {
    private readonly ApiDbContext _context;
    private readonly IPasswordHasher<Users> _passwordHasher;
    private readonly IConfiguration _configuration;

    public LoginController(ApiDbContext context, IConfiguration configuration)
    {
      _context = context;
      _passwordHasher = new PasswordHasher<Users>();
      _configuration = configuration;
    }

    [HttpPost]
    public async Task<ActionResult<Users>> Login([FromBody] LoginDto dto)
    {
      var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);

      if (user == null) return Unauthorized("User not found");

      var result = _passwordHasher.VerifyHashedPassword(user, user.Password!, dto.Password);

      if (result == PasswordVerificationResult.Failed)
      {
        return Unauthorized("Invalid password");
      }

      var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Name),
            new Claim("UserId", user.UserId.ToString())
        };

      var jwtKey = _configuration["Jwt:Key"];
      if (string.IsNullOrEmpty(jwtKey))
      {
        return StatusCode(500, "JWT key is not configured.");
      }
      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
      var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
          claims: claims,
          expires: DateTime.Now.AddHours(2),
          signingCredentials: creds);

      return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
  }
}