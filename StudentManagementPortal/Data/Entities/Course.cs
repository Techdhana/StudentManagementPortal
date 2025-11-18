using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Data.Entities
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        public string CourseName { get; set; }
        public string Department { get; set; }
        public int Semester { get; set; }
    }
}
