using _3Ta.BLL.Services;
using _3Ta.DAL.EF;
using _3Ta.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _3TaPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateUser(User u)
        {
            userService.CreateUser(u).Wait();

            return Ok();
        }
        [HttpGet("getu")]
        public IActionResult GetUser()
        {
            var u= userService.GetUsers().Result;
            return Ok(u);
        }
    }
}
