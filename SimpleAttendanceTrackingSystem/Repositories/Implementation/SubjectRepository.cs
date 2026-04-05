using SimpleAttendanceTrackingSystem.Data;
using SimpleAttendanceTrackingSystem.Models;
using SimpleAttendanceTrackingSystem.Repositories.Interface;

namespace SimpleAttendanceTrackingSystem.Repositories.Implementation
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;
        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Subject> GetAllSubjects()
        {
            return _context.Subjects.ToList();
        }
        public Subject GetSubjectById(int id)
        {
            return _context.Subjects.Find(id);
        }
        public void AddSubject(Subject subject)
        {
            _context.Subjects.Add(subject);
            _context.SaveChanges();
        }
        public void UpdateSubject(Subject subject)
        {
            _context.Subjects.Update(subject);
            _context.SaveChanges();
        }
        public void DeleteSubject(int id)
        {
            var subject = _context.Subjects.Find(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                _context.SaveChanges();
            }

        }
    }
}