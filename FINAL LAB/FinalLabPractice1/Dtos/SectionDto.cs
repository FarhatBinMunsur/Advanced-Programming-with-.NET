using FinalLabPractice1.Models;

namespace FinalLabPractice1.Dtos
{
    public class SectionDto
    {
        public string Name { get; set; }

        public string Room { get; set; }

        public string Day { get; set; }

        public Guid CourseId { get; set; }

    }
}
