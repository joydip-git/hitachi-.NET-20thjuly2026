using BaseApp.Services;

namespace BaseApp.Milldewares
{
    public class LoggerMiddleware
    {
        private RequestDelegate next;
        private ICustomLogger<string> logger;
        public LoggerMiddleware(RequestDelegate next, ICustomLogger<string> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            HttpRequest req = context.Request;
            logger.LogInformation($"Request came for this Path: {req.Path} at {DateTime.Now}");

            await next(context);

            HttpResponse res = context.Response;
            logger.LogInformation($"Response going back at: {DateTime.Now}");
        }
    }
}
