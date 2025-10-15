namespace SchoolMSS.Models.DTOs
{
    public class Profile_DTO_Post
    {
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int StudentID { get; set; }
    }
    public class Profile_DTO_Get
    {
        public int id {  get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int StudentID { get; set; }
    }
}
