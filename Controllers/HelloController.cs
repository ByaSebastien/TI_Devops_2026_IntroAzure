using Microsoft.AspNetCore.Mvc;
using TI_Devops_2026_IntroAzure.Context;
using TI_Devops_2026_IntroAzure.Entities;

namespace TI_Devops_2026_IntroAzure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController(MyDbContext Context) : ControllerBase
    {

        [HttpGet]
        public ActionResult Sayhello()
        {
            return Ok(new
            {
                Content = "Bonjour le monde!!!"
            });
        }

        [HttpGet("{id}")]
        public ActionResult<Product> Get([FromRoute] int id)
        {
            Product? product = Context.Products.SingleOrDefault(p => p.Id == id);

            if(product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
    }
}
