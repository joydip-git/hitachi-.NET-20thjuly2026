namespace BaseApp.Services
{
    public class ConsoleLogger : ICustomLogger<string>
    {
        public void LogInformation(string information)
        {
            Console.WriteLine(information);
        }
    }
}
