using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace WebApiOperaciones.Helpers
{
    public class JWTHelper
    {
        private readonly byte[] secret;
        public JWTHelper(string secrekey)
        {
            this.secret = Encoding.ASCII.GetBytes(@secrekey);
        }

        public string CreateToken(string @username)
        {
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, @username));
            var tonkenDescription = new SecurityTokenDescriptor()
            {
                Subject = claims,
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(this.secret), SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var createdtoken = tokenHandler.CreateToken(tonkenDescription);
            return tokenHandler.WriteToken(createdtoken);

        }
    }
}
