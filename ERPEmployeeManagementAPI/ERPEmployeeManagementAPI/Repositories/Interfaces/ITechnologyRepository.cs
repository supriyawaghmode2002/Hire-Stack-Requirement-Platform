using ERPEmployeeManagementAPI.Models;

namespace ERPEmployeeAPI.Repositories.Interfaces
{
    public interface ITechnologyRepository
    {
        Task<List<Technology>> GetAllAsync();
        Task<Technology?> GetByIdAsync(int id);
        Task<Technology> AddAsync(Technology tech);
        Task UpdateAsync(Technology tech);
        Task DeleteAsync(int id);

        Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId);

    }
}
