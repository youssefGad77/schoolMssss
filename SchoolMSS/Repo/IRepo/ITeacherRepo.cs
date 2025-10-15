using SchoolMSS.Models;

namespace SchoolMSS.Repo.IRepo
{
    public interface ITeacherRepo : IGenericRepo<Teacher>
    {
        Task CreateTeacherAndAssignTOClasses(Teacher teacher , IEnumerable<int> ClassIds);

        Task<IEnumerable<Teacher>> GetTeachersWhoHasMoerThanClassOrderAccordTOTheMoreStudents();
    }
}
