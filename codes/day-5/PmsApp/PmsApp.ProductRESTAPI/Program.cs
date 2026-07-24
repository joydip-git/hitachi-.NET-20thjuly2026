using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DataAccessLayer.Implementations;
using PmsApp.DataAccessLayer.Mapper;
using PmsApp.DTOs;
using PmsApp.ProductRESTAPI.Mapper;
using PmsApp.Repository.Context;
using PmsApp.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Action<DbContextOptionsBuilder> contextAction = (contextBuilder) => contextBuilder.UseSqlServer(builder.Configuration.GetConnectionString("HitachiDbConStr"));
//contextBuilder.Options
builder.Services.AddDbContext<HitachiDbContext>(contextAction, ServiceLifetime.Singleton);
builder.Services.AddSingleton<IDataAccessManager<Product, int>, ProductDataAccessManager>();
builder.Services.AddSingleton<IProductBusinessService, ProductService>();
Action<IMapperConfigurationExpression> profileAction = (config) =>
{
    config.AddProfile<EntityToDTOMapper>();
    config.AddProfile<CQRSMapper>();
};
builder.Services.AddAutoMapper(profileAction);

Action<CorsOptions> setupAction = options => options.AddPolicy(
    "mypolicy",
    policyBuilder => policyBuilder
    .WithOrigins("*")
    .WithHeaders("*")
    .WithMethods("*")
    );
builder.Services.AddCors(setupAction);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(
    options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration.GetSection("Jwt:Issuer").Value,
            ValidAudience = builder.Configuration.GetSection("Jwt:Audience").Value,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
