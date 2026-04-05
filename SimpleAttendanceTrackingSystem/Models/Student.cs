using System.ComponentModel.DataAnnotations;

namespace SimpleAttendanceTrackingSystem.Models
{

//    o StudentId: Unique identifier for the student(e.g., 1, 2, 3). 
//o Name: The student’s name(e.g., "Ali Ahmed"). 
//o Email: The student’s email(e.g., "ali@gmail.com"). 

    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Student()
        {
            
        }
        public List<Attendance>? Attendances { get; set; } = new List<Attendance>();
    }
}
