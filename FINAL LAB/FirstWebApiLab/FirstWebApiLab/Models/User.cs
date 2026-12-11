using System.ComponentModel.DataAnnotations;

namespace FirstWebApiLab.Models
{
    public class User
    {

        [Key]
        public Guid Id { get; set; }

        public string? Name { get; set; }


        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        
        public List<Course>? course{ get; set; }


    }
}
