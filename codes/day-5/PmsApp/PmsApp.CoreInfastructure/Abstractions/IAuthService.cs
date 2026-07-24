using PmsApp.DTOs;

namespace PmsApp.CoreInfastructure.Abstractions
{
    public interface IAuthService
    {
        User Register(User user);
        bool Authenticate(User user);
    }
}
