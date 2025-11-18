using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Data.Entities
{
    public class Marks
    {
        [Key]
        public int MarksId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int MarksValue { get; set; }
    }
}
