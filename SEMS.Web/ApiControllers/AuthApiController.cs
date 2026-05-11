using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SEMS.Application.DTOs;
using SEMS.Domain.Entities;
using SEMS.Infrastructure.Data;
using SEMS.Infrastructure.Identity;

namespace SEMS.Web.ApiControllers;

[ApiController, Route("api/auth")]
public sealed class AuthApiController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ApplicationDbContext db, IConfiguration config) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterStudentRequest request)
    {
        if (request.Password != request.ConfirmPassword) return BadRequest(new { message = "Passwords do not match." });
        var user = new ApplicationUser { UserName = request.Email, Email = request.Email, DisplayName = $"{request.FirstName} {request.LastName}" };
        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);
        await users.AddToRoleAsync(user, "Student");
        db.Students.Add(new Student { UserId = user.Id, StudentNumber = request.StudentNumber, FirstName = request.FirstName, LastName = request.LastName, Email = request.Email });
        await db.SaveChangesAsync();
        return Ok(new { token = await CreateTokenAsync(user), user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null) return Unauthorized();
        var result = await signIn.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded) return Unauthorized();
        return Ok(new { token = await CreateTokenAsync(user), user.Email });
    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        var roles = await users.GetRolesAsync(user);
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Id), new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Email, user.Email ?? string.Empty), new(ClaimTypes.Name, user.DisplayName) };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
