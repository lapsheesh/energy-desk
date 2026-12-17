using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<InfoService>();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>(opt=>opt.UseNpgsql(
 builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Set ConnectionStrings__Default")));
builder.Services.AddScoped<TicketStore>();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddSingleton(key);
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidIssuer = Project.Name, ValidAudience = "local-vue",
        IssuerSigningKey = key, ValidateIssuerSigningKey = true,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(o=>o.AddDefaultPolicy(policy=>policy.WithOrigins("http://localhost:5173")
 .WithMethods("GET","POST","PATCH").WithHeaders("Content-Type","Authorization")));
var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Use(async (ctx,next)=>{
 try { await next(); }
 catch(DbUpdateConcurrencyException) {
  await Results.Problem(statusCode:409,title:"Обновите запись").ExecuteAsync(ctx);
 }
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
if(app.Environment.IsDevelopment()) DemoAccounts.Initialize(app);
app.MapControllers();
app.Run();
