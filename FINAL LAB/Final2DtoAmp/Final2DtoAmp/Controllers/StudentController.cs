using AutoMapper;
using Final2DtoAmp.Dto;
using Final2DtoAmp.EF;
using Microsoft.AspNetCore.Http;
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

        [HttpGet("viewstudent")]
        public IActionResult ViewStudent(Guid id)
        {
            var result = context.Students.Include(s => s.Profile).FirstOrDefault(s=>s.Id==id);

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

            var student = mapper.Map<StudentDto>(result);

            return Ok(student);
            
        }
    }
}
