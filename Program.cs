using BaratrumApi.Data;
using BaratrumApi.Models;
using BaratrumApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<PasswordHashService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var passwordHashService = scope.ServiceProvider.GetRequiredService<PasswordHashService>();

    var admin = await context.Admins.FirstOrDefaultAsync(a => a.Email == "admin@gmail.com");

    if (admin == null)
    {
        context.Admins.Add(new Admin
        {
            AdminName = "Administrator",
            Email = "admin@gmail.com",
            Password = passwordHashService.HashPassword("admin")
        });
    }
    else
    {
        admin.AdminName = "Administrator";
        admin.Password = passwordHashService.HashPassword("admin");
    }

    await context.SaveChangesAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();