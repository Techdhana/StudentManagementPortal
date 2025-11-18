//using Microsoft.EntityFrameworkCore;
//using StudentManagementPortal.Data;
//using StudentManagementPortal.Data.Entities;

//namespace StudentManagementPortal.Services
//{
//    public class AuthService
//    {
//        private readonly ApplicationDbContext _db;

//        public AuthService(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        public async Task<User> LoginAsync(string username, string password)
//        {
//            return await _db.Users
//                .FirstOrDefaultAsync(x => x.Username == username && x.PasswordHash == password);
//        }
//    }
//}
