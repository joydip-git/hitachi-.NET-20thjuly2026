namespace BaseApp.Services
{
    public class FileLogger : ICustomLogger<Stream>
    {
        public void LogInformation(Stream information)
        {
            Console.WriteLine("using stream...");
        }
    }
}
