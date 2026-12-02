using Libreria.Api.Auth;
using Libreria.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<LibreriaDb>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Libreria") ?? "Data Source=libreria.db"));

builder.Services
    .AddAuthentication(BasicAuthHandler.SchemeName)
    .AddScheme<BasicAuthOptions, BasicAuthHandler>(BasicAuthHandler.SchemeName, o =>
    {
        o.Usuario = builder.Configuration["Auth:Usuario"] ?? "admin";
        o.Clave = builder.Configuration["Auth:Clave"] ?? "admin";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<LibreriaDb>().CrearOActualizar();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers().RequireAuthorization();

app.Run();
