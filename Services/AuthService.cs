using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReserveSpaces.Models;
using ReserveSpaces.Repositories.Interfaces;
using ReserveSpaces.Services.Interfaces;
using ReserveSpaces.Utils;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ReserveSpaces.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _config;
        public AuthService(IAuthRepository authRepository, IConfiguration config)
        {
            _authRepository = authRepository;
            _config = config;
        }
        public async Task<string> Login(string loggUser, string userPassword)
        {
            var user = await _authRepository.Login(loggUser);
            if (user == null) return "Usuario no encontrado";

            Boolean isValid = PasswordHasher.Verify(userPassword, user.PasswordHash);

            if (!isValid) return "No esta autenticado.";

            return GenerateJwtToken(user);
        }

        public string GenerateJwtToken(User user)
        {
            var secretKey = _config.GetSection("JwtSettings:SecretKey").Value;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                //new Claim(ClaimTypes.Role, user.Rol?.Rol ?? user.RolId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config.GetSection("JwtSettings:Issuer").Value,
                audience: _config.GetSection("JwtSettings:Audience").Value,
                claims: claims,
                expires: DateTime.Now.AddDays(1), // El token expira en 24h
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}