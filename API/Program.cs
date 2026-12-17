
using API.Interfaces;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Identity;
using API.Data;
using Microsoft.EntityFrameworkCore;
using API.models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// JWT autentikointi
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    var tokenKey = builder.Configuration["TokenKey"] ?? throw new Exception("Token Key Not Found");
    

    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    };

    o.MapInboundClaims = false;
});

// Palveluiden rekisteröinti rajapintojen kautta
// TrainingGroup, Feeding, TrainingLog, Dog, User
builder.Services.AddScoped<ITrainingGroupService, TrainingGroupService>();
builder.Services.AddScoped<IFeedingService, FeedingService>();
builder.Services.AddScoped<ITrainingLogService, TrainingLogService>();
builder.Services.AddScoped<IDogService, DogService>();
builder.Services.AddScoped<IUserService, UserService>();

// Salasanan hashaus
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQlite yhteys
builder.Services.AddDbContext<DataContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();