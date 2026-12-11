namespace WebApiFrontend.Models
{
    public class User
    {

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string password { get; set; }

        public List<Course>? course { get; set; }


    }
}
