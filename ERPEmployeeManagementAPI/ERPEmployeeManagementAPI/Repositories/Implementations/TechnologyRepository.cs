using ERPEmployeeAPI.Repositories.Interfaces;
using ERPEmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeAPI.Repositories
{
    public class TechnologyRepository : ITechnologyRepository
    {
        private readonly ErpEmployeeDbContext _context;

        public TechnologyRepository(ErpEmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Technology>> GetAllAsync()
        {
            return await _context.Technologies.ToListAsync();
        }

        public async Task<Technology?> GetByIdAsync(int id)
        {
            return await _context.Technologies.FindAsync(id);
        }

        public async Task<Technology> AddAsync(Technology tech)
        {
            _context.Technologies.Add(tech);
            await _context.SaveChangesAsync();
            return tech;
        }

        public async Task UpdateAsync(Technology tech)
        {
            _context.Technologies.Update(tech);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tech = await _context.Technologies.FindAsync(id);
            if (tech != null)
            {
                _context.Technologies.Remove(tech);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId)
        {
            return await _context.JobApplications
                .Where(x => x.TechnologyId == technologyId)
                .ToListAsync();
        }

    }
}
