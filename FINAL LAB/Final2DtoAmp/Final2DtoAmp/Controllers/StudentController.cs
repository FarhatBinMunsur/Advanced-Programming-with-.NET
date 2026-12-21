using AutoMapper;
using Final2DtoAmp.Dto;
using Final2DtoAmp.EF;
using Final2DtoAmp.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Final2DtoAmp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(AppDbContext context,IMapper mapper) : ControllerBase
    {
        //private readonly IMapper _mapper=mapper;

        [HttpGet]
        public IActionResult ViewStudents()
        {
            var result = context.Students.Include(s => s.Profile);

            //var student = new StudentDto()
            //{
            //    Name = result.Name,
            //    Email = result.Email,
            //    Dept = result.Dept,

            //    ProfileDto = new()
            //    {
            //        Address = result.Profile.Address,
            //        HSCPassingYear = result.Profile.HSCPassingYear,
            //        HSCResult = result.Profile.HSCResult
            //    }

            //};

            var student = mapper.Map<List<StudentDto>>(result);

            return Ok(student);
            
        }

        [HttpGet("{id}")]
        public IActionResult FindStudent(Guid id)
        {
            var student = context.Students.Find(id);

            if(student==null)return NotFound();

            var dto = mapper.Map<StudentDto>(student);

            return Ok(dto);
        }

        [HttpPost]
        public IActionResult Createstudent(StudentDto dto)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            var student=mapper.Map<Student>(dto);
            context.Students.Add(student);
            context.SaveChanges();

            var resultDto=mapper.Map<StudentDto>(student);

            return CreatedAtAction(nameof(FindStudent), new { id = student.Id }, resultDto);

        }

        [HttpPut]

        public IActionResult UpdateStudent(Guid id, [FromBody]StudentUpdateDto  dto)
        {
            if(ModelState.IsValid == false) return BadRequest(ModelState);


            var student=context.Students.Find(id);

            if(student== null) return NotFound();

            //var result = mapper.Map<Student>(dto);

            mapper.Map(dto,student);
            
            context.SaveChanges();

            return Ok(dto);

        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(Guid id)
        {

            var student = context.Students.Find(id);

            if(student== null) return BadRequest();

            context.Students.Remove(student);
            context.SaveChanges();

            return NoContent();
        }
    }
}
