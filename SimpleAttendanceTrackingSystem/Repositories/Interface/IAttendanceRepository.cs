using SimpleAttendanceTrackingSystem.Models;

namespace SimpleAttendanceTrackingSystem.Repositories.Interface
{
    public interface IAttendanceRepository
    {
        public List<Attendance> GetAllAttendances();
        public Attendance GetAttendanceById(int id);
        public void AddAttendance(Attendance attendance);
        public void UpdateAttendance(Attendance attendance);
        public void DeleteAttendance(int id);
    }
}
