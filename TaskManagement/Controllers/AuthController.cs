using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.DbContexts;
using TaskManagement.Dtos.Auth;
using TaskManagement.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TaskManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TaskManagementContext _dbContext;
        private readonly IConfiguration _configuration;

        public AuthController(TaskManagementContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        [HttpPost("Signup")]
        public IActionResult Signup([FromBody] SignupDto signupDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(signupDto.Username) ||
                    string.IsNullOrWhiteSpace(signupDto.Email) ||
                    string.IsNullOrWhiteSpace(signupDto.Password))
                {
                    return BadRequest(new Exception("Username, Email And Password Are Required"));
                }

                // Validate duplicate emails
                var isEmailExist = _dbContext.Users.Any(x => x.Email.ToUpper() == signupDto.Email.ToUpper());
                if (isEmailExist)
                {
                    return BadRequest(new Exception("Email Already Exist"));
                }

                // Validate duplicate usernames
                var isUsernameExist = _dbContext.Users.Any(x => x.Username.ToUpper() == signupDto.Username.ToUpper());
                if (isUsernameExist)
                {
                    return BadRequest(new Exception("Username Already Exist"));
                }

                var user = new User
                {
                    Id = 0,
                    Username = signupDto.Username,
                    Email = signupDto.Email,
                    HashedPassword = BCrypt.Net.BCrypt.HashPassword(signupDto.Password)
                };

                _dbContext.Users.Add(user);
                _dbContext.SaveChanges();

                return Ok(user.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var user = _dbContext.Users.FirstOrDefault(x => x.Email.ToUpper() == loginDto.Email.ToUpper());

                if (user == null)
                {
                    return Unauthorized(new Exception("Invalid Email Or Password"));//401
                }

                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.HashedPassword))
                {
                    return Unauthorized(new Exception("Invalid Email Or Password"));//401
                }

                var token = GenerateToken(user);

                return Ok(token);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        private TokenDto GenerateToken(User user)
        {
            // Claims => UserId, Username, Email
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenSettings = new JwtSecurityToken(
                    claims: claims,
                    signingCredentials: creds,
                    expires: DateTime.Now.AddDays(1)
                );

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.WriteToken(tokenSettings);

            return new TokenDto { Token = token };
        }
    }
}
