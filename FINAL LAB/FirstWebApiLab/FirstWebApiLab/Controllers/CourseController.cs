using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FirstWebApiLab.Guard;
using FirstWebApiLab.Models;
using FirstWebApiLab.EF;

namespace FirstWebApiLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(AppDbContext context) : ControllerBase
    {


        [SessionAuthorizer]
        [HttpPost]
        public IActionResult CreateCourse(Course course)
        {
            context.Courses.Add(course);
            context.SaveChanges();

            return Ok();
        }

        [HttpGet("getcourse")]
        public IActionResult GetCourses()
        {
            
            var courses=context.Courses.ToList();

            if (courses==null) {
                return BadRequest();
            }
            return Ok(courses);    
        }
    }
}
