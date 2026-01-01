
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using talabatDomain.core.models.identity;
using talabatDomain.core.services;

namespace talapat.services
{
    public class tokeenservicess : ItokenServices
    {
        private readonly IConfiguration _config;

        public tokeenservicess(IConfiguration config)
        {
            _config = config;
        }
        public async Task<string> GetTokenasync(appuser user,UserManager<appuser> usermanger)
        {
           
            // 1. Create Private Claims
            var AuthClaims = new List<Claim>()
             {
                 new Claim(ClaimTypes.GivenName, user.displayname),
                 new Claim(ClaimTypes.Email, user.Email)
              };

            // 2. Get User Roles from Identity
            var UserRoles = await usermanger.GetRolesAsync(user);

            foreach (var Role in UserRoles)
            {
                AuthClaims.Add(new Claim(ClaimTypes.Role, Role));
            }
            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));

            var Token = new JwtSecurityToken(
                issuer: _config["JWT:ValidIssuer"],
                audience: _config["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(double.Parse(_config["JWT:DurationInDays"])),
                claims: AuthClaims,
                signingCredentials: new SigningCredentials(AuthKey, SecurityAlgorithms.HmacSha256Signature)
            );

            return new JwtSecurityTokenHandler().WriteToken(Token);
            // ** هنا هتكمل كود توليد الـ Token **
            // signingCredentials
            // expiration
            // tokenDescriptor
            // jwtSecurityTokenHandler

            // في الآخر return token
            return ""; // رجع التوكن بعد ما تكمله

        }

      
    }
}
