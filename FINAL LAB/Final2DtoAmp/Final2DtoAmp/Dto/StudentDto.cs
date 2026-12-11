using Final2DtoAmp.Model;

namespace Final2DtoAmp.Dto
{
    public class StudentDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string Dept { get; set; }

        public ProfileDto? Profile { get; set; }


    }
}
