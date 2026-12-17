using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
public record LoginDto(string Login,string Password);
[ApiController,Route("api/auth")]
public class LoginController(AppDbContext db):ControllerBase{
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
  return SignIn(new ClaimsPrincipal(claims),"Bearer");
 }
 [HttpGet("me"),Authorize]
 public IActionResult Me()=>Ok(new {id=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
  name=User.Identity!.Name,role=User.FindFirstValue(ClaimTypes.Role)});
}
