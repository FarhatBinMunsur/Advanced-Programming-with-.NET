using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FirstWebApiLab.Models
{
    public class Course
    {
        [Required]
        public string courseID {  get; set; }

        
        public string? courseName {  get; set; }

        
        public int credit {  get; set; }

        [JsonIgnore]
        public List<User>? users { get; set; }
    }
}
