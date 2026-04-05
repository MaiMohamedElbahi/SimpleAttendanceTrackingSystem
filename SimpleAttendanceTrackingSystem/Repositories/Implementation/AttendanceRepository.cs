using SimpleAttendanceTrackingSystem.Data;
using SimpleAttendanceTrackingSystem.Models;
using SimpleAttendanceTrackingSystem.Repositories.Interface;

namespace SimpleAttendanceTrackingSystem.Repositories.Implementation
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;
        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Attendance> GetAllAttendances()
        {
            return _context.Attendances.ToList();
        }
        public Attendance GetAttendanceById(int id)
        {
            return _context.Attendances.Find(id);
        }
        public void AddAttendance(Attendance attendance)
        {
            _context.Attendances.Add(attendance);
            _context.SaveChanges();
        }
        public void UpdateAttendance(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            _context.SaveChanges();
        }
        public void DeleteAttendance(int id)
        {
            var attendance = _context.Attendances.Find(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                _context.SaveChanges();
            }
        }
    }
}
