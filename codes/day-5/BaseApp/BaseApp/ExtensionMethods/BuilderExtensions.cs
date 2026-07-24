using BaseApp.Services;
using System.Runtime.CompilerServices;

namespace BaseApp.ExtensionMethods
{
    public static class BuilderExtensions
    {
        public static IServiceCollection AddLoggers(this IServiceCollection services)
        {
            services.AddSingleton<ICustomLogger<string>, ConsoleLogger>();
            services.AddSingleton<ICustomLogger<Stream>, FileLogger>();
            return services;
        }
    }
}
