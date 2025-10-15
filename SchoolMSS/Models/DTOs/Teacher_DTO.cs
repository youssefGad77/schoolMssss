namespace SchoolMSS.Models.DTOs
{
    public class Teacher_DTO_Post
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }

        public IEnumerable<int> ClassIds { get; set; }

    }
}
