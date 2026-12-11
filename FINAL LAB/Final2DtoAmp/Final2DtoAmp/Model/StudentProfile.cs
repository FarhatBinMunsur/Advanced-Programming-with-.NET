namespace Final2DtoAmp.Model
{
    public class StudentProfile
    {
        //id(pk), address, hsc_passing_year, hsc_result, user_id(fk)
        public Guid id { get; set; }

        public string Address { get; set; }

        public string? HSCPassingYear { get; set; }

        public string HSCResult { get; set; }

        public Guid StudentID { get; set; }

        public Student student { get; set; }

    }
}
