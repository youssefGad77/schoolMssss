using System.ComponentModel.DataAnnotations;

namespace SchoolMSS.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MaxLength(50)]
        public string Specialization { get; set; }

        public IEnumerable<Class> classes { get; set; }
    }
}
