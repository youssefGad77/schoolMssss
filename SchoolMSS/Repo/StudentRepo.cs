using Microsoft.EntityFrameworkCore;
using SchoolMSS.Models;
using SchoolMSS.Models.Data;
using SchoolMSS.Repo.IRepo;

namespace SchoolMSS.Repo
{
    public class StudentRepo : GenericRepo<Student>, IStudentRepo
    {
        public StudentRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Student>> GetAllSudentsWithClassesAndSubject()
        {
            var students = await _context.Students.Include(x => x.Class).Include(x => x.Subjects).Include(x => x.StudentProfile).ToListAsync();

          return students;
        }

        public async Task<Student> GetStudentWithProfileAndListOfSubjectsAndGrades(int id)
        {
            var s = await _context.Students.Include(x => x.StudentProfile).Include(x => x.Subjects).Include(x => x.Class).FirstOrDefaultAsync(x => x.Id == id);
            return s;
            

            
        }
    }
}
