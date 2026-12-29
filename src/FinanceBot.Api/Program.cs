using FinanceBot.Api.Endpoints;
using FinanceBot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

var app = builder.Build();

app.MapWahaWebhook();

app.Run();
