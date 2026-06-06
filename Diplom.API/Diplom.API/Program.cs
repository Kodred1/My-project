using Diplom.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.WebHost.UseUrls("http://*:5000");

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();
