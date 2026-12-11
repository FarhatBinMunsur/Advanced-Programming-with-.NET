using FirstWebApiLab.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FirstWebApiLab.Models;
using FirstWebApiLab.Guard;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApiLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        //[SessionAuthorizer]
        public IActionResult GetUser()
        {
            var users = context.Users.Include(u=>u.course).ToList();

            if (users == null)
            {
                return NotFound();
            }

            return Ok(users);
        }

        //[HttpPost("postuser")]
        //public IActionResult PostUser(User user)
        //{
        //    var checkUser = context.Users.FirstOrDefault(u=>u.Email==user.Email);

        //    if (checkUser != null) {
        //        return BadRequest(new {Message="Email already Exist"});
        //    }
        //    context.Users.Add(user);
        //    context.SaveChanges();

        //    return Ok();
        //}

        [HttpPost("postuser")]
        public IActionResult PostUser(User user)
        {
            //check unique email 
            var checkUser = context.Users.FirstOrDefault(u => u.Email == user.Email);

            if (checkUser != null)
            {
                return BadRequest(new { Message = "Email already Exist" });
            }

            var courseID=user.course.Select(c=>c.courseID).ToList();

            var existingCourses=context.Courses.Where(c=>courseID.Contains(c.courseID)).ToList();

            user.course = existingCourses;

            context.Users.Add(user);
            context.SaveChanges();

            return Ok(user);
        }

        [HttpPost("login")]
        
        public IActionResult Login(User user)
        {
            var Targetuser=context.Users.FirstOrDefault(u=>u.Email==user.Email && u.Password==user.Password);

            if(Targetuser== null)
            {
                return BadRequest("Invalid Email or pass");
            }

            HttpContext.Session.SetString("Email", Targetuser.Email);

            return Ok();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var delUser = context.Users.FirstOrDefault(u => u.Id == id);

            if (delUser == null) { 
            
                return NotFound();
            }

            context.Users.Remove(delUser);
            context.SaveChanges();

            return Ok();
        }

        [HttpPatch("update")]
        public IActionResult UpdateUser(Guid id,User user)
        {
            var Targetuser = context.Users.FirstOrDefault(u => u.Id == id);

            if (Targetuser == null)
            {
                return NotFound();
            }

            Targetuser.Email = user.Email;
            Targetuser.Password = user.Password;
            Targetuser.Name = user.Name;

            var courseID = user.course.Select(c => c.courseID).ToList();

            var existingCourses = context.Courses.Where(c => courseID.Contains(c.courseID)).ToList();

            Targetuser.course = existingCourses;

            context.SaveChanges();
            return Ok();
        }
    }
}
