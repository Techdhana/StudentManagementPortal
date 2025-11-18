using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementPortal.Data.Entities
{
    public class TeacherCourse
    {
        [Key]
        public int Id { get; set; }

        public int TeacherId { get; set; }
        public int CourseId { get; set; }

        [ForeignKey("TeacherId")]
        public Teacher Teacher { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }
    }
}
