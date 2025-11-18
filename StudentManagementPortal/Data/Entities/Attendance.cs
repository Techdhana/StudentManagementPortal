using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Data.Entities
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }
}
