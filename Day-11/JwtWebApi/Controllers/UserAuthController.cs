using JwtWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post(User user)
        {
            if (user == null)
            {
                return BadRequest("Invalid Request : Please provide Username and Password first.");
            }
            else
            {
                if((user.UserName == "vicky") && (user.UserPwd == "vicky"))
                {
                    var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("mmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm"));
                    var signinCredential = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                    var tokenOptions = new JwtSecurityToken(
                        issuer: "http://localhost:7287",
                        audience: "http://localhost:7287",
                        claims: new List<Claim>(),
                        expires: DateTime.Now.AddMinutes(500000),
                        signingCredentials: signinCredential
                        );
                    var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
                    return Ok(new AuthenticationResponses { Token = tokenString });
                };
            }
            return Unauthorized();
        }
    }
}
