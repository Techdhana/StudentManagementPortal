//using Microsoft.EntityFrameworkCore;
//using StudentManagementPortal.Data;
//using StudentManagementPortal.Data.Entities;

//namespace StudentManagementPortal.Services
//{
//    public class LoginService
//    {
//        private readonly ApplicationDbContext _context;

//        public LoginService(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<User?> LoginAsync(string username, string password)
//        {
//            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
//                return null;

//            return await _context.Users
//                .FirstOrDefaultAsync(u => u.Username == username
//                                       && u.PasswordHash == password
//                                       && u.IsActive);
//        }
//    }
//}
