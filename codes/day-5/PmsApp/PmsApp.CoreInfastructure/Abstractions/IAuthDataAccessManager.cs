using PmsApp.DTOs;

namespace PmsApp.CoreInfastructure.Abstractions
{
    public interface IAuthDataAccessManager
    {
        User RegsiterUser(User user);
        bool AuthenticateUser(User user);
    }
}
