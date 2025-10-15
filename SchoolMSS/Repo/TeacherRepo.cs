using System.Linq;
using Microsoft.EntityFrameworkCore;
using SchoolMSS.Models;
using SchoolMSS.Models.Data;
using SchoolMSS.Repo.IRepo;

namespace SchoolMSS.Repo
{
    public class TeacherRepo : GenericRepo<Teacher>, ITeacherRepo
    {
        public TeacherRepo(AppDbContext context) : base(context)
        {
        }

        public async Task CreateTeacherAndAssignTOClasses(Teacher teacher , IEnumerable<int> ClassIds)
        {
            teacher.classes =   await _context.Classes.Where(x=> ClassIds.Contains(x.Id)).ToListAsync();
            await Create(teacher);
            await Save();

        }

        

        public async Task<IEnumerable<Teacher>> GetTeachersWhoHasMoerThanClassOrderAccordTOTheMoreStudents()
        {
            var teachers = await _context.Teachers.Include(x=> x.classes).ThenInclude(x=>x.Students).ToListAsync();
            return teachers;
        }
    }
}
