using ERPEmployeeAPI.Repositories.Interfaces;
using ERPEmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ErpEmployeeDbContext _context;

        public UserRepository(ErpEmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
