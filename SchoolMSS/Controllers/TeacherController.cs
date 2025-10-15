using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolMSS.Models;
using SchoolMSS.Models.DTOs;
using SchoolMSS.Repo.IRepo;

namespace SchoolMSS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {


        public ITeacherRepo _teacherRepo;

        public TeacherController(ITeacherRepo teacherRepo)
        {
            _teacherRepo = teacherRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeacher(Teacher_DTO_Post dto)
        {
            var t = new Teacher
            {
                Name = dto.Name,
                Email = dto.Email,
                Specialization = dto.Specialization
            };

            await _teacherRepo.CreateTeacherAndAssignTOClasses(t, dto.ClassIds);
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var t = await _teacherRepo.GetTeachersWhoHasMoerThanClassOrderAccordTOTheMoreStudents();
            if(t == null) return NotFound();

            var res = t.Where(x=> x.classes.Count() > 1).OrderByDescending(x=> x.classes.Sum(x=> x.Students.Count()))
                .Select(x=> new
                {
                    ID = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Specialization = x.Specialization,
                    Classes = x.classes.Select(x=> new
                    {
                        ID = x.Id,
                        Name = x.Name,
                        StudentCount = x.Students.Count(),
                    }),
                    Students = x.classes.Sum(x=> x.Students.Count())
                }).ToList();

            return Ok(res);
        }
    } 
}
