using _3TA_App.BLL.Services;
using _3TA_App.DAL.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static _3TA_App.BLL.Services.IUserServices;

namespace _3TA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserServices _userService) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userService.GetUsers().Result;
            return Ok(users);
        }
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            _userService.CreateUser(user).Wait();
            return Ok();
        }
    }
}
