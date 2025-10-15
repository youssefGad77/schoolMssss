using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace SchoolMSS.Models
{
    [Index(nameof(Name),IsUnique =true)]
    public class Class
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string  Grade { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int Capacity { get; set; }

        public int TeacherID { get; set; }
        [ForeignKey("TeacherID")]
        [JsonIgnore]
        public Teacher ? Teacher {  get; set; }

        public IEnumerable<Student> Students { get; set; }

    }
}
