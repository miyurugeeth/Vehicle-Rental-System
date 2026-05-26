using VehicleRentalAPI.Models;
using Microsoft.EntityFrameworkCore;
using VehicleRentalAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Controllers and CORS
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin() // Allows your VS Code Live Server to connect
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 3. Configure the HTTP request pipeline
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
// --- AUTOMATIC DATABASE SEEDING ---
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // If no users exist, create the default admin!
    if (!dbContext.Users.Any())
    {
        dbContext.Users.Add(new User 
        { 
            Username = "admin", 
            PasswordHash = "12345", 
            Role = "Admin", 
            Status = "Active" 
        });
        dbContext.SaveChanges();
        Console.WriteLine("Admin user automatically created!");
    }
}
// ----------------------------------
app.Run();