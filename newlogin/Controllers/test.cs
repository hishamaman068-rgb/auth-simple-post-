using LoginApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoginApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class Authcontroller : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult login(Login login)
        {
            if (login.Email=="admin123@gmail.com"&&
                login.Password == "123")
            {
                return Ok("login successfull");
            }
            return Unauthorized("invalid emailor password");
        }
    }
}