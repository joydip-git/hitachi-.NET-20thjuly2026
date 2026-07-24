using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PmsApp.AuthServer.Tokens
{
    public class TokenManager(IConfiguration config) : ITokenManager
    {
        private IConfiguration config = config;
        public string GenerateToken(string userName)
        {
            SecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetSection("Jwt:SecretKey").Value));

            SigningCredentials signingCredentials = new SigningCredentials(key: key, SecurityAlgorithms.HmacSha256);

            Claim[] claims =
                [
                    new Claim(type:JwtRegisteredClaimNames.Name, value:userName)
                ];
            JwtSecurityToken accessToken = new JwtSecurityToken(
                issuer: config.GetSection("Jwt:Issuer").Value,
                audience: config.GetSection("Jwt:Audience").Value,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: signingCredentials
                );
            var token = new JwtSecurityTokenHandler().WriteToken(accessToken);
            return token;
        }
    }
}
