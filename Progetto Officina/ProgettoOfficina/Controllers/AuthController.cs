using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProgettoOfficina.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProgettoOfficina.Controllers
{
    [ApiController]
    [Route("Auth")]
    public class AuthController : Controller
    {
        [HttpPost("login")]
        public IActionResult LoginProcedure(UserLogin objUser)
        {

            if ((objUser.UserName == "Miryddyn" || objUser.UserName == "admin") && objUser.Password!=null)
            {
                objUser.UserType = "ADMIN";
            }
            else if((objUser.UserName == "Segretaria" || objUser.UserName == "user") && objUser.Password != null)
            {
                objUser.UserType = "USER";
            }
            else if(objUser.UserName!= "" && objUser.Password != null)
            {
                objUser.UserType = "CUSTOMER";
            }
            else
            {
                return Unauthorized();
            }

            string strIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "";
            string strAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "";
            string strSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "";
            int intDebug = Convert.ToInt32(Environment.GetEnvironmentVariable("JWT_DEBUG") ?? "0");

            //Creazione dei Claims
            List<Claim> claimsList = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, objUser.UserName),
                new Claim("TypeUserLogged",objUser.UserType),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            // Creazione dell'algoritmo di cifratura e stabilisco la chiave
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(strSecret));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenJwt = new JwtSecurityToken(
                issuer: strIssuer,
                audience: strAudience,
                claims: claimsList,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );
            
            var tipoUtente = claimsList.FirstOrDefault(c => c.Type == "TypeUserLogged")?.Value;
            var token = new JwtSecurityTokenHandler().WriteToken(tokenJwt);
            var risultato = new { tipoUtente, token };

            return Ok(risultato);
        }


    }
}
