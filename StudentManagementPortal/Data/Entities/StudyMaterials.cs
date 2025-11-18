using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Data.Entities
{
    public class StudyMaterials
    {
        [Key]
        public int MaterialId { get; set; }

        public int CourseId { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public int UploadedBy { get; set; }
    }
}
