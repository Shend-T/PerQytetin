using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Middleware;
using PerQytetin.Api.Presentation.Engagement;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

// Abonimet & Agregimi (Engagement)
builder.Services.AddEngagementModule();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Abonimet & Agregimi – endpoint-et kërkojnë autentikimin (Identity, Dita 8).
app.MapEngagementEndpoints();

app.Run();
