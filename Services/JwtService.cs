using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PhysioVisionAPI.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string username, int roleId, int companyId,int userId, string fullname, bool isVerified)
        {
            var claims = new[]
            {
             new Claim(ClaimTypes.Name,username),
             new Claim(ClaimTypes.Role,roleId.ToString()),
             new Claim("CompanyId",companyId.ToString()),
             new Claim("UserId",userId.ToString()),
             new Claim("FullName",fullname),
             new Claim("isVerified",isVerified.ToString())
     };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtConfig:Issuer"],
                audience: _configuration["JwtConfig:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JwtConfig:TokenValidityMins"])),   
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
