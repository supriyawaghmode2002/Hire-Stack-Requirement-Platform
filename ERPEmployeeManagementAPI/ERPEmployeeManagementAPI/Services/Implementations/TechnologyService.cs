using ERPEmployeeAPI.DTOs;
using ERPEmployeeAPI.Repositories.Interfaces;
using ERPEmployeeAPI.Services.Interfaces;
using ERPEmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeAPI.Services
{
    public class TechnologyService : ITechnologyService
    {
        private readonly ITechnologyRepository _repo;
        private readonly ErpEmployeeDbContext _context;

        public TechnologyService(ITechnologyRepository repo,  ErpEmployeeDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<List<TechnologyDto>> GetAllAsync()
        {
            return await _context.Technologies
                .Select(t => new TechnologyDto
                {
                    TechnologyId = t.TechnologyId,
                    TechnologyName = t.TechnologyName
                })
                .ToListAsync();
        }

        public async Task<TechnologyDto?> GetByIdAsync(int id)
        {
            var tech = await _repo.GetByIdAsync(id);
            if (tech == null) return null;

            return new TechnologyDto
            {
                TechnologyId = tech.TechnologyId,
                TechnologyName = tech.TechnologyName
            };
        }

        public async Task<TechnologyDto> CreateAsync(TechnologyDto dto)
        {
            var tech = new Technology
            {
                TechnologyName = dto.TechnologyName
            };

            await _repo.AddAsync(tech);

            dto.TechnologyId = tech.TechnologyId;
            return dto;
        }

        public async Task UpdateAsync(int id, TechnologyDto dto)
        {
            var tech = await _repo.GetByIdAsync(id);
            if (tech == null)
                throw new Exception("Technology not found");

            tech.TechnologyName = dto.TechnologyName;
            await _repo.UpdateAsync(tech);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId)
        {
            return await _repo.GetApplicationsByTechnologyIdAsync(technologyId);
        }


    }
}
