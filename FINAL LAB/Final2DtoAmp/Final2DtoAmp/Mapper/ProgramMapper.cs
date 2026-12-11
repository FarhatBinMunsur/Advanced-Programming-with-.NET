using Final2DtoAmp.Dto;
using Final2DtoAmp.Model;
using AutoMapper;

namespace Final2DtoAmp.Mapper
{
    public class ProgramMapper:Profile
    {
        public ProgramMapper()
        {

           
            CreateMap<Student,StudentDto>();

            CreateMap<StudentProfile, ProfileDto>();



        }
    }
}
