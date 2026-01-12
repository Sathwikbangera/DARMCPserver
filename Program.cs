using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<RandomNumberTools>()
    .WithTools<SearchDarLocationsTool>()
    .WithTools<WeatherTools>();

var app = builder.Build();

app.MapMcp();

app.Run("http://localhost:5000/");
