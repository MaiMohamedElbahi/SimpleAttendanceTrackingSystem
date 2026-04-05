using Microsoft.AspNetCore.Http.HttpResults;
using SimpleAttendanceTrackingSystem.Data;
using SimpleAttendanceTrackingSystem.Models;
using SimpleAttendanceTrackingSystem.Repositories.Interface;

namespace SimpleAttendanceTrackingSystem.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }
        public Student GetStudentById(int id)
        {
            return _context.Students.Find(id);
        }
        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public void UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }
        public void DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }

        }
    }
}
