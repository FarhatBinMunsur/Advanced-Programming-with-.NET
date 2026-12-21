using AutoMapper;
using FinalLabPractice1.Dtos;
using FinalLabPractice1.EF;
using FinalLabPractice1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace FinalLabPractice1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(AppDbContext context,IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult getCourses()
        {
            var crs = context.Courses.Include(c=>c.Sections).ToList();

            if (crs == null) return NotFound();

            var courses = mapper.Map<List<CourseDto>>(crs);

            return Ok(courses);
        }

        [HttpPost]
        public IActionResult CreateCourse(CourseDto cdt)
        {
            var crs=mapper.Map<Course>(cdt);    //object of Course 

            context.Courses.Add(crs);
            context.SaveChanges();

            return Ok();

        }

        [HttpDelete]
        public IActionResult DltCourse(Guid id)
        {
            var crs = context.Courses.Find(id);

            if(crs == null) return NotFound();

            context.Courses.Remove(crs);
            context.SaveChanges();

            return NoContent();
        }

        [HttpPut]
        public IActionResult UpdateCrs(Guid id,[FromBody] CourseDto dto) {
            var crs = context.Courses.Find(id);

            if (crs == null) return NotFound();

            mapper.Map(dto, crs);

            context.SaveChanges();

            return NoContent();
        }

        [HttpGet("Courses")]
        public IActionResult FilterCourse(string type,string semesterId)
        {
            var course = context.Courses.Include(c=>c.Sections).Where(c=>c.Type == type && c.SemesterId==semesterId).ToList();

            if (course == null) return NotFound();

            return Ok(mapper.Map<List<CourseDto>>(course));
        }

        [HttpGet("CoursesPagination")]
        public IActionResult FilterCoursePagination(string type, string semesterId,int pagenumber=1,int pagesize=1)
        {

            if(pagenumber<=0 && pagesize <= 0)
            {
                return BadRequest();

            }


            var course = context.Courses.Include(c => c.Sections).Where(c => c.Type == type && c.SemesterId == semesterId);

            var totalCount=course.Count();

            var pagination=course.OrderBy(c=>c.Name).Skip((pagenumber-1)*pagesize).Take(pagesize).ToList();

            var result = mapper.Map<List<CourseDto>>(pagination);

            return Ok(
                new
                {
                    totalCount = totalCount,
                    pageNumber = pagenumber,
                    pageSize = pagesize,
                    data = result
                });
        }
    }
}
