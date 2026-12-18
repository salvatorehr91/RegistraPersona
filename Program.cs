using Microsoft.EntityFrameworkCore;
// using Microsoft.IdentityModel.Tokens;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Leer cadena de conexión desde appsettings.json
var connectionString = builder.Configuration.GetConnectionString("SqlConnection");
var connectiondbContext = builder.Configuration.GetConnectionString("ConexionDbContext");


// Registrar DbContext con SQL Server
builder.Services.AddDbContext<RegistraPersona.Context.ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<RegistraPersona.Context.ConexionSqlServer>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<RegistraPersona.Context.ConexionDbContext>(options =>
    options.UseSqlServer(connectiondbContext));

builder.Services.AddAuthorization();
//END


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
