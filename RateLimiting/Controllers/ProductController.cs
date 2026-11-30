using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RateLimiting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        public IActionResult GetProduct()
        {
            return Ok(new { ıd = 1, naem = "kali", price = 20 });
        }



        [HttpPost]
        public IActionResult Saveroduct()
        {
            return Ok(new { Status="Success"});
        }

    }
}
