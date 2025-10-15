using SchoolMSS.Models;

namespace SchoolMSS.Repo.IRepo
{
    public interface IStudentRepo : IGenericRepo<Student>
    {
        Task<IEnumerable<Student>> GetAllSudentsWithClassesAndSubject();
        Task<Student> GetStudentWithProfileAndListOfSubjectsAndGrades(int id);
    }
}
