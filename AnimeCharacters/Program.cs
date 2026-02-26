using AnimeCharacters.Data;
using AnimeCharacters.Repositories;
using AnimeCharacters.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.
//builder.Services.AddSingleton<AppDbContext>();
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IAnimeRepository, AnimeRepository>();
//builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration).CreateLogger();

builder.Services.AddMemoryCache();

//builder.Host.UseSerilog();
builder.Services.AddControllers();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseHttpsRedirection();

app.UseAuthorization();
  
    app.MapControllers();

app.Run();
