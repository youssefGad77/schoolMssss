using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolMSS.Models;
using SchoolMSS.Models.DTOs;
using SchoolMSS.Repo.IRepo;

namespace SchoolMSS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        readonly IGenericRepo<Student> _Student;
        readonly IGenericRepo<StudentProfile> _ProStudent;
        readonly IStudentRepo _studentRepo;

        public StudentController(IGenericRepo<Student> student , IGenericRepo<StudentProfile> proStudent , IStudentRepo _StudentProfile)
        {
            _Student = student;
            _ProStudent = proStudent;
            this._studentRepo = _StudentProfile;

        }
        [HttpPost]
        public async Task<IActionResult> CreateUserAndProfiles(Student_DTO_Post dto)
        {
            if (dto == null || dto.Profile == null) return BadRequest();

            

            var exist = await _Student.GetAll();
            if (exist.Any(x => x.Email == dto.Email)) return BadRequest("Email is already Exist");

            var stu = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                ClassID = dto.ClassID
                
            };

            await _Student.Create(stu);
            await _Student.Save();

            var profile = new StudentProfile
            {
                Address = dto.Profile.Address,
                DateOfBirth = dto.Profile.DateOfBirth,
                StudentID = dto.Profile.StudentID
            };
            await _ProStudent.Save();
            return Created();
            
            
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var s = await _studentRepo.GetAllSudentsWithClassesAndSubject();

            var students = s.OrderByDescending(x => x.StudentProfile.DateOfBirth).GroupBy(x => x.Class.Grade)
                .Select(x => new
                {
                    Grade = x.Key,
                    Count = x.Count(),
                    Students = x.Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Email= x.Email,
                        Phone = x.Phone,
                        Class = new
                        {
                            ID = x.Class.Id,
                            Name = x.Class.Name,
                            Grade = x.Class.Grade,
                            Capacity = x.Class.Capacity,
                            
                        },
                        Subjects = x.Subjects.Select(x=>new
                        {
                            ID = x.Id,
                            Name = x.Name,
                            code = x.Code,
                            Description = x.Description
                        }),
                        Profile = new
                        {
                            Id = x.StudentProfile.Id,
                            Address = x.StudentProfile.Address,
                            DateOfBirth = x.StudentProfile.DateOfBirth
                        }
                    }).ToList()
                }).ToList();
                
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var student = await  _studentRepo.GetStudentWithProfileAndListOfSubjectsAndGrades(id);
            if (student == null) return NotFound();
            var s = new
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Phone = student.Phone,
                Grade = student.Class?.Grade,
                Subjects = student.Subjects.Select(x=>new
                {
                    ID = x.Id,
                    Name = x.Name,
                    Code = x.Code,
                    Description = x.Description
                }).ToList()
            };

            return Ok(s);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id , Student_DTO_Update dto)
        {
            var student = await _studentRepo.GetById(id);
            if (student == null) return BadRequest();

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.ClassID = dto.ClassID;

            _studentRepo.Update(student);
            await _studentRepo.Save();
            return Ok();
        }

    }
}
