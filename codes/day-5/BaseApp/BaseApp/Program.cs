using BaseApp.ExtensionMethods;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

//registering required services with IServiceCollection
builder.Services.AddLoggers();
builder.Services.AddControllers();

WebApplication host = builder.Build();

//chaining the moddlewares in the middleware pipeline using WebApplication
host.UseLoggerMiddleware();
host.MapControllers();

await host.RunAsync();