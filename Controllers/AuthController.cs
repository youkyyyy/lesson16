using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using lesson16.Data;
using lesson16.DTOs;
using lesson16.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace lesson16.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext dbContext, IConfiguration config)
        {
            _dbContext = dbContext;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateAccount(RegisterDto request)
        {
            var userExists = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (userExists != null)
                return BadRequest("пользователь уже существует");

            var newUser = new User
            {
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "Customer"
            };

            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            return Ok("аккаунт создан");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Authenticate(LoginDto request)
        {
            var account = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (account == null)
                return BadRequest("аккаунт не найден");

            var passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash);

            if (!passwordValid)
                return BadRequest("неверные данные");

            var jwtToken = BuildToken(account);

            return Ok(new { token = jwtToken });
        }

        private string BuildToken(User account)
        {
            var jwtSection = _config.GetSection("Jwt");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection["Key"]!)
            );

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var identityClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Name, account.UserName),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Role, account.Role)
            };

            var tokenDescriptor = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: identityClaims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
