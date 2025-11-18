using Microsoft.EntityFrameworkCore;
using StudentManagementPortal.Components.Pages;
using StudentManagementPortal.Data.Entities;

namespace StudentManagementPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<TeacherCourse> TeacherCourse { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Marks> Marks { get; set; }
        public DbSet<StudyMaterials> StudyMaterials { get; set; }
    }
}


//using Microsoft.EntityFrameworkCore;

//namespace StudentManagementPortal.Data
//{
//    public class ApplicationDbContext : DbContext
//    {
//        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//            : base(options)
//        {
//        }

//        public DbSet<Student> Students => Set<Student>();
//    }
//}
