using System.Text;
using DevBoard.Application.Interfaces;
using DevBoard.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DevBoard.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration; 

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        } 
        

        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }


        
        public string GenerateAccessToken(User user)
        {
            var secret = _configuration["Jwt:Secret"];

            var claims = new[]
            {
            new Claim("Id", user.Id.ToString()),  // So the API knows hoe is the making the request 
            new Claim("Email", user.Email),       // useful for display purposes
            new Claim("Role", user.Role.ToString()) // so the API knows if the user is Admin or a Member
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }

   }

