using Domain.Database;
using FitaminCruler;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Configure Services
// =======================

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Coachify;Integrated Security=True;Trust Server Certificate=True")));

// Add Controllers
builder.Services.AddControllers();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<FitaminImporter>();
// اگر سرویس‌های دیگه نیاز داری، اینجا اضافه کن
builder.Services.AddScoped<FitaminImporter>();

var app = builder.Build();

// =======================
// Configure Middleware
// =======================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// اگر نیاز به Authentication/Authorization داری:
// app.UseAuthentication();
// app.UseAuthorization();

// Map Controllers
app.MapControllers();

// =======================
// Run the application
// =======================
app.Run();