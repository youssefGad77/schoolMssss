using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SchoolMSS.Models
{
    public class StudentProfile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        [JsonIgnore]
        public Student ? Student {  get; set; }
    }
}
