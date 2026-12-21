using Final2DtoAmp.Dto;
using Final2DtoAmp.Model;
using AutoMapper;

namespace Final2DtoAmp.Mapper
{
    public class ProgramMapper:Profile
    {
        public ProgramMapper()
        {

           
            //CreateMap<Student,StudentDto>();

            CreateMap<StudentProfile, ProfileDto>();

            //CreateMap<StudentDto, Student>();

            CreateMap<ProfileDto,StudentProfile>();

            CreateMap<StudentUpdateDto, Student>();

            //Reverse Mapping - duita alada mapping likhar dorkar nai
            CreateMap<Student,StudentDto>().ReverseMap();

            //CreateMap<Student, StudentDto>().
            //    ForMember(d => d.Name, op => op.MapFrom(s => s.Name.ToUpper())).ReverseMap();



        }
    }
}
