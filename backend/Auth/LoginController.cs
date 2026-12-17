using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
public record LoginDto(string Login,string Password);
[ApiController,Route("api/auth")]
public class LoginController(AppDbContext db, SymmetricSecurityKey key):ControllerBase{
 [HttpPost("login")]
 public IActionResult Login(LoginDto input){
  var u=db.Users.SingleOrDefault(x=>x.Login==input.Login);
  if(u==null || u.PasswordHash=="!disabled" || new PasswordHasher<Staff>()
    .VerifyHashedPassword(u,u.PasswordHash,input.Password)==PasswordVerificationResult.Failed)
    return Unauthorized();
  var claims=new ClaimsIdentity(new[]{
    new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()),
    new Claim(ClaimTypes.Name,u.DisplayName),
    new Claim(ClaimTypes.Role,u.Role)},"Bearer");
  var jwt = new JwtSecurityToken(Project.Name, "local-vue", claims.Claims,
    expires: DateTime.UtcNow.AddMinutes(30),
    signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
  return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(jwt) });
 }
 [HttpGet("me"),Authorize]
 public IActionResult Me()=>Ok(new {id=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
  name=User.Identity!.Name,role=User.FindFirstValue(ClaimTypes.Role)});
}
