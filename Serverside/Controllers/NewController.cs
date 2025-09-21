using Microsoft.AspNetCore.Mvc;
using Serverside.Services;

namespace Serverside.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewController : Controller
    {

        [HttpGet]
        public ActionResult<string> GetHi()
        {
            return Ok("jessa/donde");

        }
    }
}
