//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace StudentManagementPortal.Data.Entities
//{
//    public class Student
//    {
//        [Key]
//        public int StudentId { get; set; }

//        public Guid UserId { get; set; }

//        [ForeignKey("UserId")]
//        public User User { get; set; }

//        public string Name { get; set; }
//        public DateTime? DOB { get; set; }
//        public string Mobile { get; set; }
//        public string Department { get; set; }
//        public int? Year { get; set; }
//    }
//}



namespace StudentManagementPortal.Data
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
    }
}
