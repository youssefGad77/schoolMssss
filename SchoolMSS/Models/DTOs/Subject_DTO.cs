using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SchoolMSS.Models;

namespace SchoolMSS.Models.DTOs
{
    public class Subject_DTO_Post
    {
        public string Name { get; set; }
        public string Code { get; set; }
        
        public string Description { get; set; }

        public IEnumerable<int> ?StudentIds { get; set; }
    }
    public class Subject_DTO_Get
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }

        public string Description { get; set; }

        public IEnumerable<Student_DTO_Get> StudentS { get; set; }
    }
}
