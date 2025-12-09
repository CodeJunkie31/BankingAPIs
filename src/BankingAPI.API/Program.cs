using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BankingAPI.Application.DependencyInjection;
using BankingAPI.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Our layers
builder.Services.AddApplicationLayer();
builder.Services.AddInfrastructureLayer(builder.Configuration);

// Auth (later)
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// redirect root to swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

public partial class Program { } // for tests
