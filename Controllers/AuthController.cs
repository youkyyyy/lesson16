using lesson16.Data;
using lesson16.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace lesson16.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("register")]
        public IActionResult Register(string email, string password)
        {
            foreach (var u in _db.Users)
            {
                if (u.Email == email)
                {
                    return BadRequest("пользователь уже существует");
                }
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Customer"
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok("пользователь создан");
        }

        [HttpPost("login")]
        public IActionResult Login(string email, string password)
        {
            User? foundUser = null;

            foreach (var u in _db.Users)
            {
                if (u.Email == email)
                {
                    foundUser = u;
                    break;
                }
            }

            if (foundUser == null || !BCrypt.Net.BCrypt.Verify(password, foundUser.PasswordHash))
            {
                return Unauthorized("неверные email или пароль");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, foundUser.Id.ToString()),
                new Claim(ClaimTypes.Role, foundUser.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
    }
}
