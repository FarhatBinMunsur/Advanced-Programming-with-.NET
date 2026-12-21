using AutoMapper;
using FinalLabPractice1.Dtos;
using FinalLabPractice1.Models;

namespace FinalLabPractice1.Mapping
{
    public class AppMapping:Profile
    {
        public AppMapping() {
            CreateMap<Section, SectionDto>().ReverseMap();
            CreateMap<Course, CourseDto>().ReverseMap();
        }

    }
}
