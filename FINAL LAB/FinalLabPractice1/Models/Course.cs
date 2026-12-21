using System.ComponentModel.DataAnnotations;

namespace FinalLabPractice1.Models
{
    public class Course
    {
        //• Course: Id, Name, CourseCode, Type(theory or lab), Credit, SemesterId


        [Key]
        public Guid Id {  get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string CourseCode {  get; set; }

        public string Type {  get; set; }

        public int Credit {  get; set; }

        public string SemesterId {  get; set; }

        public List<Section> Sections { get; set; }=new List<Section>();
    }
}
