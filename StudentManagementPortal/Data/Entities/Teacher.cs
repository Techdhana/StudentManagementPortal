using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementPortal.Data.Entities
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public string Name { get; set; }
        public string Department { get; set; }
        public string Qualification { get; set; }
    }
}
