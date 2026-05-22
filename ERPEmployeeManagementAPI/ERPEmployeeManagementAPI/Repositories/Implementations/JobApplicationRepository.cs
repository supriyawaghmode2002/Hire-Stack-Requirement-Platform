using ERPEmployeeManagementAPI.Models;
using ERPEmployeeManagementAPI.Repositories.Interfaces;
using ERPEmployeeManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeManagementAPI.Repositories.Implementations
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly ErpEmployeeDbContext _context;

        public JobApplicationRepository(ErpEmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobApplication>> GetAllApplicationsAsync()
        {
            return await _context.JobApplications.ToListAsync();
        }

        public async Task<JobApplication?> ReviewApplicationAsync(int applicationId)
        {

            var application = await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);

            if (application == null)
                return null;

            application.Status = "Reviewed";
            application.ReviewedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return application;
            return await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);
        }

        public async Task<JobApplication?> ReviewApplicationAsync(
            int applicationId,
            int technologyId,
            string resumePath)
        {
            return await _context.JobApplications
                .FirstOrDefaultAsync(x =>
                    x.JobApplicationId == applicationId &&
                    x.TechnologyId == technologyId &&
                    x.ResumePath == resumePath
                );
        }

        public async Task<JobApplication> ApplyAsync(JobApplication application)
        {
            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();
            return application;
        }

        public async Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId)
        {
            return await _context.JobApplications
                .Where(x => x.TechnologyId == technologyId)
                .ToListAsync();
        }

        public async Task<JobApplication?> RejectApplicationAsync(int applicationId)
        {
            var application = await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);

            if (application == null)
                return null;

            application.Status = "Rejected";
            application.ReviewedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return application;
        }

        public async Task<JobApplication?> RejectApplicationAsync(int applicationId, string? remark)
        {
            var application = await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);

            if (application == null)
                return null;

            application.Status = "Rejected";
            application.HrRemarks = remark;   
            application.ReviewedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return application;
        }

        private readonly IEmailService _emailService;

        public JobApplicationRepository(
            ErpEmployeeDbContext context,
            IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<JobApplication?> SendExamLinkAsync(int applicationId, string examLink)
        {
            var application = await _context.JobApplications
                .Include(x => x.User) 
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);

            if (application == null)
                return null;

            application.ExamLink = examLink;
            application.Status = "ExamSent";
            application.ReviewedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            // 🔥 EMAIL SEND
            var subject = "Exam Link for Your Application";
            var body = $@"
        <h3>Dear Candidate,</h3>
        <p>Your exam link is below:</p>
        <a href='{examLink}'>{examLink}</a>
        <br/><br/>
        <p>Best Regards,<br/>HR Team</p>";

            await _emailService.SendEmailAsync(
                application.User.Email,
                subject,
                body);

            return application;
        }


        public async Task<JobApplication?> GetApplicationByIdAsync(int applicationId)
        {
            return await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == applicationId);
        }

        // 🔥 Save Changes
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }





    }
}
