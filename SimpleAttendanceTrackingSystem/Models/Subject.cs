using System.ComponentModel.DataAnnotations;

namespace SimpleAttendanceTrackingSystem.Models
{
//    o SubjectId: Unique identifier for the subject.
//o   Name: The subject name (e.g., "Math"). 

    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public Subject()
        {

        }
        public List<Attendance>? Attendances { get; set; } = new List<Attendance>();

    }
}
