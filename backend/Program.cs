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
app.MapControllers();
app.Run();
