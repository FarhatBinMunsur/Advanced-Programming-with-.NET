using System.Text.Json.Serialization;

namespace WebApiFrontend.Models
{
    public class Course
    {
        public string courseID { get; set; }

        public string? courseName { get; set; }
       
        public int credit { get; set; }

        [JsonIgnore]
        public List<User>? users { get; set; }
    }
}
