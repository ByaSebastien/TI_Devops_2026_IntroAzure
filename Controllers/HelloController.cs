using Microsoft.AspNetCore.Mvc;

namespace TI_Devops_2026_IntroAzure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {

        [HttpGet]
        public ActionResult Sayhello()
        {
            return Ok(new
            {
                Content = "Bonjour le monde!!!"
            });
        }
    }
}
