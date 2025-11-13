using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TechnicalTestApi.Models;

namespace TechnicalTestApi.Services
{

    public interface IAuthService
    {
        AuthResponse? Login(string email, string password);
        AuthResponse? Register(string username, string password, string email);
    }

    public class AuthService : IAuthService
    {
        private static List<User> _users = new()
        {
            new User { Id = "1", Username = "admin", Password = "admin123", Email = "admin@example.com" },
            new User { Id = "2", Username = "usuario", Password = "pass123", Email = "user@example.com" }
        };

        private readonly string _jwtKey = "9b6e84d0529d647954fcbdde7bf18aba";

        public AuthResponse? Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u =>
           u.Email == email && u.Password == password);

            if (user == null)
                return null;

            var token = GenerateJwtToken(user);

            return new AuthResponse
            {
                Token = token
            };
        }
        public AuthResponse? Register(string username, string password, string email)
        {
            if (_users.Any(u => u.Username == username))
                return null;

            var newUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                Username = username,
                Password = password,
                Email = email
            };

            _users.Add(newUser);

            var token = GenerateJwtToken(newUser);

            return new AuthResponse
            {
                Token = token
            };
        }
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim("id", user.Id),
                new Claim("username", user.Username),
                new Claim("email", user.Email)
            }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
