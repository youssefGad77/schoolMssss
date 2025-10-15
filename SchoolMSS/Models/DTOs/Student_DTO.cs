namespace SchoolMSS.Models.DTOs
{
    public class Student_DTO_Post
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Profile_DTO_Post Profile { get; set; }
        public int ClassID { get; set; }

    }
    public class Student_DTO_Update
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int ClassID { get; set; }

    }
    public class Student_DTO_Get
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        
        public int ClasID { get; set; }
        public Profile_DTO_Get Profile { get; set; }
        public IEnumerable<Subject_DTO_Get> ?Subjects { get; set; }
    }
}
