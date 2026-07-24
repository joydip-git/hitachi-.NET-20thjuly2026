using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PmsApp.AuthServer.Tokens;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DataAccessLayer.Implementations;
using PmsApp.DataAccessLayer.Mapper;
using PmsApp.Repository.Context;
using PmsApp.Services;

var builder = WebApplication.CreateBuilder(args);

Action<IMapperConfigurationExpression> profileAction = (config) =>
{
    config.AddProfile<EntityToDTOMapper>();
};
builder.Services.AddAutoMapper(profileAction);
Action<DbContextOptionsBuilder> contextAction = (contextBuilder) => contextBuilder.UseSqlServer(builder.Configuration.GetConnectionString("HitachiDbConStr"));
//contextBuilder.Options
builder.Services.AddDbContext<HitachiDbContext>(contextAction, ServiceLifetime.Singleton);
builder.Services.AddSingleton<IAuthDataAccessManager, AuthManager>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<ITokenManager, TokenManager>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
