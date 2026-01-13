using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPWebApi_introduktion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {

        [HttpGet]
        public IActionResult CheckResult()
        {

            return Ok("123 hallå");
        }
    }
}
