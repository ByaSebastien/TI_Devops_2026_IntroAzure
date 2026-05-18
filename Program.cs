using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TI_Devops_2026_IntroAzure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MyDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Main")));

builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(c =>
    {
        c.AllowAnyHeader();
        c.AllowAnyMethod();
        c.AllowAnyOrigin();
    });
});

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
