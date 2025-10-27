using Microsoft.EntityFrameworkCore;
using PremiumCalculator.Data;
using PremiumCalculator.PremiumService;

var builder = WebApplication.CreateBuilder(args);

// ✅ CORS configuration (Allow everything for local dev)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();

    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPremiumService, PremiumService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ✅ Order of middleware is critical
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ CORS MUST come before authorization
app.UseCors("AllowAll");

app.UseAuthorization();

// ✅ Handle preflight OPTIONS requests (important)
app.MapControllers();
app.MapMethods("{*path}", new[] { "OPTIONS" }, () => Results.Ok());

app.Run();
