using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Helpers
{
    public static class JwtHelper
    {
        public static string GenerateToken(User user, IConfiguration config)
        {
            var key = config["Jwt:Key"];
            var issuer = config["Jwt:Issuer"];
            var audience = config["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(key))
                throw new Exception("JWT Key is missing in appsettings.json (Jwt:Key).");

            if (string.IsNullOrWhiteSpace(issuer))
                throw new Exception("JWT Issuer is missing in appsettings.json (Jwt:Issuer).");

            if (string.IsNullOrWhiteSpace(audience))
                throw new Exception("JWT Audience is missing in appsettings.json (Jwt:Audience).");

            // ✅ Determine role from actual type (TPH subclasses)
            var role = user switch
            {
                Admin => "admin",
                Hire => "hire",
                JobSeeker => "jobseeker",
                _ => "jobseeker"
            };

            var claims = new List<Claim>
            {
                // UserId is already a string GUID in your model
                new Claim(ClaimTypes.NameIdentifier, user.UserId),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role),

                // Optional helpful claims (safe)
                new Claim("firstName", user.FirstName ?? string.Empty),
                new Claim("lastName", user.LastName ?? string.Empty)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

