using System.ComponentModel.DataAnnotations;

namespace Final2DtoAmp.Model
{
    public class Student
    {

        //id(pk), name, email, password, department and relation with profile

        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public string Dept { get; set; }

        public StudentProfile? Profile { get; set; }

    }
}
