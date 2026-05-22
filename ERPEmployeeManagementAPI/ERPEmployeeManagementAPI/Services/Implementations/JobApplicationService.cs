using ERPEmployeeManagementAPI.Models;
using ERPEmployeeManagementAPI.Repositories.Interfaces;
using ERPEmployeeManagementAPI.Services.Interfaces;
using ERPEmployeeManagementAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeManagementAPI.Services.Implementations
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _repository;
        private readonly IWebHostEnvironment _env;
        private readonly IEmailService _emailService; 
         private readonly ErpEmployeeDbContext _context;

        public JobApplicationService(
            IJobApplicationRepository repository,
            IWebHostEnvironment env,
            IEmailService emailService, ErpEmployeeDbContext context)
        {
            _repository = repository;
            _env = env;
            _emailService = emailService;
            _context = context;
        }

        // ✅ Get All
        public async Task<List<JobApplication>> GetAllApplicationsAsync()
        {
            return await _repository.GetAllApplicationsAsync();
        }

        // ✅ Get By Id → DTO
        public async Task<ReviewApplicationRequestDto?> GetByIdAsync(int id)
        {
            var app = await _repository.GetApplicationByIdAsync(id);

            if (app == null)
                return null;

            return new ReviewApplicationRequestDto
            {
                ApplicationId = app.JobApplicationId,
              //  CandidateName = app.User?.FullName, // adjust if property name different
               // Status = app.Status
            };
        }

        // ✅ APPLY JOB (Resume Upload)
        public async Task<JobApplication> ApplyAsync(
            int userId,
            ApplyJobApplicationRequestDto request)
        {
            if (request.Resume == null || request.Resume.Length == 0)
                throw new Exception("Resume file is required");

            var uploadsFolder = Path.Combine(
                _env.ContentRootPath,
                "Uploads",
                "Resumes"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(request.Resume.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Resume.CopyToAsync(stream);
            }

            var resumePath = $"Uploads/Resumes/{fileName}";

            var application = new JobApplication
            {
                UserId = userId,
                TechnologyId = request.TechnologyId,
                ResumePath = resumePath,
                Status = "Applied",
                AppliedOn = DateTime.Now
            };

            return await _repository.ApplyAsync(application);
        }

        // ✅ Review Application
        public async Task<JobApplication?> ReviewApplicationAsync(
            int applicationId,
            ApplicationReviewRequestDto request)
        {
            return await _repository.ReviewApplicationAsync(
                applicationId,
                request.TechnologyId,
                request.ResumePath
            );
        }

        // ✅ Sync Score
        public async Task<JobApplication?> SyncScoreAsync(int applicationId)
        {
            var application = await _repository.GetApplicationByIdAsync(applicationId);

            if (application == null)
                return null;

            var random = new Random();
            application.ExamScore = random.Next(35, 100);
            application.Status = "ScoreSynced";
            application.ReviewedOn = DateTime.Now;

            await _repository.SaveAsync();

            return application;
        }

        // ✅ Get by Technology
        public async Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId)
        {
            return await _repository.GetApplicationsByTechnologyIdAsync(technologyId);
        }

        // ✅ Reject
        public async Task<JobApplication?> RejectApplicationAsync(int applicationId, string? remark)
        {
            return await _repository.RejectApplicationAsync(applicationId, remark);
        }

        public async Task<JobApplication?> ReviewApplicationAsync(int applicationId)
        {
            return await _repository.ReviewApplicationAsync(applicationId);
        }


        public Task<JobApplication?> RejectApplicationAsync(int applicationId)
        {
            throw new NotImplementedException();
        }

        public async Task<JobApplication?> RRejectApplicationAsync(int applicationId)
        {
            return await _repository.RejectApplicationAsync(applicationId, null);
        }


        public async Task<JobApplication?> SendExamLinkAsync(int id, string link)
        {
            // 1️⃣ application fetch
            var app = await _context.JobApplications
                .FirstOrDefaultAsync(x => x.JobApplicationId == id);

            if (app == null)
                return null;

            // 2️⃣ user fetch using FK
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.UserId == app.UserId);

            if (user == null || string.IsNullOrEmpty(user.Email))
                throw new Exception("User email not found");

            // 3️⃣ email body
            var subject = "Online Exam Link";
            var body = $"Hello,\n\nYour exam link:\n{link}\n\nBest of luck.";

            // 4️⃣ send mail
            await _emailService.SendEmailAsync(user.Email, subject, body);

            // 5️⃣ optional — save link
            app.ExamLink = link;
            await _context.SaveChangesAsync();

            return app;
        }


    }
}
