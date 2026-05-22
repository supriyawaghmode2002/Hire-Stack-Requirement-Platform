using ERPEmployeeAPI.DTOs;
using ERPEmployeeAPI.Helpers;
using ERPEmployeeAPI.Repositories.Interfaces;
using ERPEmployeeAPI.Services.Interfaces;
using ERPEmployeeManagementAPI.Models;
using System.IdentityModel.Tokens.Jwt;

namespace ERPEmployeeAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly JwtTokenHelper _jwtHelper;

        public UserService(IUserRepository repo, JwtTokenHelper jwtHelper)
        {
            _repo = repo;
            _jwtHelper = jwtHelper;
        }

        public async Task<LoginTokenResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Invalid email or password");

            var hashedPassword = PasswordHelper.HashPassword(dto.Password);

            if (user.PasswordHash != hashedPassword)
                throw new Exception("Invalid email or password");

            var token = _jwtHelper.GenerateToken(user.UserId, user.Role);

            return new LoginTokenResponseDto
            {
                Token = token,
                UserId = user.UserId,
                Role = user.Role
            };
        }


        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _repo.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("Email already registered");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                Role = "Candidate",
                IsEmployee = false
            };

            await _repo.AddAsync(user);
            return "User registered successfully";
        }
    }
}
