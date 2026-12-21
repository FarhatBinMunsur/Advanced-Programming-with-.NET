using System.ComponentModel.DataAnnotations;

namespace Final2DtoAmp.Dto
{
    public class StudentUpdateDto
    {
        [MinLength(3)]
        [MaxLength(50)]
        public string Name {  get; set; }

        public string email { get; set; }

        public string dept {  get; set; }


    }
}
