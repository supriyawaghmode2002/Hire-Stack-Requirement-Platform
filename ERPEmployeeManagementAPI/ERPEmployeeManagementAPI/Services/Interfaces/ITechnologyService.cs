using ERPEmployeeAPI.DTOs;
using ERPEmployeeManagementAPI.Models;

namespace ERPEmployeeAPI.Services.Interfaces
{
    public interface ITechnologyService
    {
        Task<List<TechnologyDto>> GetAllAsync();
        Task<TechnologyDto?> GetByIdAsync(int id);
        Task<TechnologyDto> CreateAsync(TechnologyDto dto);
        Task UpdateAsync(int id, TechnologyDto dto);
        Task DeleteAsync(int id);

        Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId);


    }

}
