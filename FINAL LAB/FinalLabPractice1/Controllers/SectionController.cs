using AutoMapper;
using FinalLabPractice1.Dtos;
using FinalLabPractice1.EF;
using FinalLabPractice1.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace FinalLabPractice1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionController(AppDbContext context,IMapper mapper) : ControllerBase
    {

        //[HttpGet]
        //public IActionResult getSections()
        //{

        //}

        [HttpPost]
        public IActionResult CreateSec(SectionDto dto)
        {

            var section = mapper.Map<Section>(dto);

            context.Sections.Add(section);
            context.SaveChanges();

            return Ok();
        }
    }
}
