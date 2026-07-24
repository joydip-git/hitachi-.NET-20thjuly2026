using BaseApp.Milldewares;

namespace BaseApp.ExtensionMethods
{
    public static class PipelineMiddlewareExtensions
    {
        public static IApplicationBuilder UseLoggerMiddleware(this IApplicationBuilder applicationBuilder)
        {
            return applicationBuilder.UseMiddleware<LoggerMiddleware>();
        }
    }
}
