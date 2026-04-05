using SimpleAttendanceTrackingSystem.Models;

namespace SimpleAttendanceTrackingSystem.Repositories.Interface
{
    public interface IStudentRepository
    {
        public List<Student> GetAllStudents();
        public Student GetStudentById(int id);
        public void AddStudent(Student student);
        public void UpdateStudent(Student student);
        public void DeleteStudent(int id);
    }
}
