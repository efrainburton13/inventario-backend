using ApiBack.Domain.Entities;
using ApiBack.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ApiBack.Controllers.UsersController
{
  [ApiController]
  [Route("api/[controller]")]
  public class UsersController : ControllerBase
  {
    private readonly ApiDbContext _context;
    private readonly IPasswordHasher<Users> _passwordHasher;
    private readonly IConfiguration _configuration;

    public UsersController(ApiDbContext context, IConfiguration configuration)
    {
      _context = context;
      _passwordHasher = new PasswordHasher<Users>();
      _configuration = configuration;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Users>>> GetUsers()
    {
      var users = await _context.Users.ToListAsync();
      return Ok(users);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Users>> CreateUser([FromBody] CreateUserDto dto)
    {
      var user = new Users
      {
        UserName = dto.UserName.ToLower().Replace(" ", "_"), // Assuming UserName is unique and formatted
        Name = dto.Name,
        LastName = dto.LastName,
        UserType = dto.UserType
      };

      // Hashear la contraseña
      user.Password = _passwordHasher.HashPassword(user, dto.Password);

      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Users>> GetUserById(int id)
    {
      var user = await _context.Users.FindAsync(id);

      if (user == null) return NotFound();

      return Ok(user);
    }
  }
}