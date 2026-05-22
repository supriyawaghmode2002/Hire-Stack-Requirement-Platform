using ERPEmployeeManagementAPI.Models;

namespace ERPEmployeeAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> AddAsync(User user);
    }
}
