using Microsoft.AspNetCore.Mvc;

namespace BaseApp
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : Controller
    {
        [Route("welcome")]
        [HttpGet]
        public ActionResult<string> Welcome()
        {
            OkObjectResult result = this.Ok("welcome to controller based RESTful API");
            return result;
        }
    }
}
