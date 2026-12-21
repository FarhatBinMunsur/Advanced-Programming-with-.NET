using System.ComponentModel.DataAnnotations;

namespace FinalLabPractice1.Dtos
{
    public class CourseDto
    {
        

        [Required]
        public string Name { get; set; }

        [Required]
        public string CourseCode { get; set; }

        public string Type { get; set; }

        public int Credit { get; set; }

        public string SemesterId { get; set; }

        public List<SectionDto> Sections { get; set; } = new List<SectionDto>();
    }
}
