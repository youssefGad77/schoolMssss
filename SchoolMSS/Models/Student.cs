using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SchoolMSS.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }

        [JsonIgnore]
        public StudentProfile ? StudentProfile {  get; set; }

        public int ClassID { get; set; }
        [ForeignKey("ClassID")]
        [JsonIgnore]
        public Class ?Class { get; set; }

        public IEnumerable<Subject> Subjects { get; set; }
    }
}
