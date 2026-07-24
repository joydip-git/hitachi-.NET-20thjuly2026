using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PmsApp.AuthServer.Tokens;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;

namespace PmsApp.AuthServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, ITokenManager manager) : ControllerBase
    {
        private readonly IAuthService authService = authService;

        [HttpPost]
        [Route("register")]
        public ActionResult<User> AddUser([FromBody] User user)
        {
            try
            {
                return authService.Register(user);
            }
            catch (Exception e)
            {
                return this.Problem(e.Message);
            }
        }

        [HttpPost]
        [Route("logic")]
        public ActionResult<string> Login([FromBody] User user)
        {
            try
            {
                var isValid = authService.Authenticate(user);
                return manager.GenerateToken(user.UserName);
            }
            catch (Exception e)
            {
                return this.Problem(e.Message);
            }
        }
    }
}
