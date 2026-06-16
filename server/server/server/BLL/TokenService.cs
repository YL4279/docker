using Microsoft.IdentityModel.Tokens;
using server.BLL.Interface;
using server.DAL.Interface;
using server.Models.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace server.BLL
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserDAL _userDAL;
        public TokenService(IConfiguration configuration, IUserDAL userDAL)
        {
            _configuration = configuration;
            _userDAL = userDAL;
        }
        public string GenerateToken(AuthUserDTO user)
        {
           
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _configuration["Jwt:Key"];
            //יצירת מפתח ההצפנה על בסיס ה-Key שהגדרנו ב-appsettings
            var key = Encoding.ASCII.GetBytes(keyString!);
        
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email!),
                    new Claim(ClaimTypes.Role, user.Role.ToString()),
                    new Claim(ClaimTypes.Name, $"{user.FirstName}")
                 }
                 ),

                Expires = DateTime.UtcNow.AddDays(2), // תוקף הטוקן (15 שניות מעכשיו)
                Issuer = _configuration["Jwt:Issuer"],//,מי הנפיק (ChineseSaleServer)
                Audience = _configuration["Jwt:Audience"],// למי מיועד (ChineseSaleClient)
                SigningCredentials = new SigningCredentials(  // החתימה הדיגיטלית עם המפתח הסודי
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

    }
}

