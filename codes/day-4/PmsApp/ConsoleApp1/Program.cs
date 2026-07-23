using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PmsApp.Repository.Context;

var host = ConfigureHost();


var db = host.Services.GetRequiredService<HitachiDbContext>();
db.Categories.ToList().ForEach(c => Console.WriteLine(c.CategoryName));
db.Dispose();
host.Run();
static IHost ConfigureHost()
{
    HostApplicationBuilder hostBuilder = new HostApplicationBuilder();
    hostBuilder
        .Services
        .AddDbContext<HitachiDbContext>(
        (dbOptionsBuilder) => dbOptionsBuilder.UseSqlServer(hostBuilder.Configuration.GetConnectionString("HitachiDbConStr"))
        );

    return hostBuilder.Build();
}