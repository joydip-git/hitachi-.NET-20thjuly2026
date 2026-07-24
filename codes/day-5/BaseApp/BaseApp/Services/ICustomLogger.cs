namespace BaseApp.Services
{
    public interface ICustomLogger<T>
    {
        void LogInformation(T information);
    }
}