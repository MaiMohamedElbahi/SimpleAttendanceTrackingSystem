using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SimpleAttendanceTrackingSystem.Models
{
//    o AttendanceId: Unique identifier for the record.
//o   Date: The attendance date (e.g., "2026-04-01"). 
//o Status: Present / Absent
//o   StudentId: Refers to the student.
//o   SubjectId: Refers to the subject. 
//•	Relationships: 
//o Each attendance record is linked to one student. 
//o Each attendance record is linked to one subject. 
//________________________________________

    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }

        [ForeignKey("StudentId")]
        public int StudentId { get; set; }

        [ForeignKey("SubjectId")]
        public int SubjectId { get; set; }
        // Navigation properties
        public Student? Student { get; set; } = new Student();
        public Subject? Subject { get; set; } = new Subject();
        public Attendance()
        {

        }
    }
}
