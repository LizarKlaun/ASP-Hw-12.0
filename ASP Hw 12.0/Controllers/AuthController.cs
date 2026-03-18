using ASP_Hw_12._0.Data;
using ASP_Hw_12._0.DTOs;
using ASP_Hw_12._0.Exceptions;
using ASP_Hw_12._0.Models;
using ASP_Hw_12._0.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASP_Hw_12._0.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (AppDbContext.Users.Any(u => u.Email == dto.Email))
                throw new ConflictException("User already exists");

            var user = new User
            {
                Email = dto.Email,
                Password = dto.Password,
                UserName = dto.UserName,
                Age = dto.Age
            };

            AppDbContext.Users.Add(user);

            return Created("", new
            {
                user.Id,
                user.Email,
                user.UserName
            });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = AppDbContext.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null || user.Password != dto.Password)
                throw new UnauthorizedAppException("Invalid email or password");

            return Ok(new
            {
                accessToken = _tokenService.GenerateAccessToken(),
                expiresIn = _tokenService.GetExpiration()
            });
        }
    }
}
