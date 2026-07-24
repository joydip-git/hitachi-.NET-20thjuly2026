using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;

namespace PmsApp.Services
{
    public class AuthService(IAuthDataAccessManager authManager) : IAuthService
    {
        private readonly IAuthDataAccessManager manager = authManager;
        public bool Authenticate(User user)
        {
            try
            {
                return manager.AuthenticateUser(user);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public User Register(User user)
        {
            try
            {
                return manager.RegsiterUser(user);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
