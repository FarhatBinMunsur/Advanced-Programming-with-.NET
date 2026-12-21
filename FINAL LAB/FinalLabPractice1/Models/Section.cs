using System.ComponentModel.DataAnnotations;

namespace FinalLabPractice1.Models
{
    public class Section
    {
        //Section: Id, Name, Room, Day, CourseId

        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Room {  get; set; }

        public string Day {  get; set; }

        public Guid CourseId { get; set; }

        public Course Course { get; set; }


    }
}
