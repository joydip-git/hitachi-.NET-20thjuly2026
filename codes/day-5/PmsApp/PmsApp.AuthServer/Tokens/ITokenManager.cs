namespace PmsApp.AuthServer.Tokens
{
    public interface ITokenManager
    {
        string GenerateToken(string userName);
    }
}
