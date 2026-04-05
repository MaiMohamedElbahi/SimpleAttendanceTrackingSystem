using SimpleAttendanceTrackingSystem.Models;

namespace SimpleAttendanceTrackingSystem.Repositories.Interface
{
    public interface ISubjectRepository
    {
            public List<Subject> GetAllSubjects();
            public Subject GetSubjectById(int id);
            public void AddSubject(Subject subject);
            public void UpdateSubject(Subject subject);
            public void DeleteSubject(int id);
    }
}
