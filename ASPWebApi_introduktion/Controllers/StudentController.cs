using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPWebApi_introduktion.Controllers
{
    //URL-en för att routa hit kommer att se ut så här:
    //http://localhost:5242/api/student
    [Route("api/[controller]")]
    [ApiController]

    //En controller ärver från en basklass som heter ControllerBase
    //Det tillför möjlighet att skapa upp metoder som kan kommunicera via http
    public class StudentController : ControllerBase
    {
        //En metod i ett web api kallas för en endpoint. IActionResult innebär
        //att det går att skicka data via http. Denna metoden tar emot ett get-anrop
        [HttpGet]
        public IActionResult SayHello()
        {
            return Ok("Hello world!");
        }
    }
}
