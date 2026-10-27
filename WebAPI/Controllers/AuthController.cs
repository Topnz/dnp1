using System.Security.Claims;
using System.Text;
using ApiContracts;
using BusinessLogic.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration config;
    private readonly IAuthService authService;

    public AuthController(IConfiguration config, IAuthService authService)
    {
        this.config = config;
        this.authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] LoginRequest request)
    {
        User? user = await authService.ValidateUser(request.Username, request.Password);
        if (user is null)
        {
            // Don't reveal whether the username or the password was wrong
            return Unauthorized("Invalid username or password");
        }

        string token = GenerateJwt(user);
        return Ok(token);
    }

    private string GenerateJwt(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(GenerateClaims(user)), // the payload
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256) // the signature
        };

        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
    }

    // The claims end up in the token's payload. The token is signed, NOT encrypted:
    // anyone holding it can read the claims, so never put secrets (like the password) in here.
    private static List<Claim> GenerateClaims(User user)
    {
        return
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),             // who the token is about
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // unique id of this token
            new Claim("Id", user.Id.ToString()),
            new Claim("Username", user.Username)
        ];
    }
}
