using Microsoft.AspNetCore.Identity;
public static class DemoAccounts {
 public static void Initialize(WebApplication app){
  using var scope=app.Services.CreateScope();
  var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
  var hasher=new PasswordHasher<Staff>();
  foreach(var user in db.Users.Where(u=>u.PasswordHash=="!disabled").ToList()){
   var pwd=app.Configuration["Demo:"+user.Login];
   if(pwd is {Length:>=12}) user.PasswordHash=hasher.HashPassword(user,pwd);
  }
  db.SaveChanges();
 }
}
