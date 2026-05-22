using ERPEmployeeManagementAPI.Models;

namespace ERPEmployeeManagementAPI.Services.Interfaces
{
    public interface IJobApplicationService
    {
        Task<List<JobApplication>> GetAllApplicationsAsync();

        Task<JobApplication> ApplyAsync(
            int userId,
            ApplyJobApplicationRequestDto request
        );

        Task<JobApplication?> ReviewApplicationAsync(
            int applicationId,
            ApplicationReviewRequestDto request
        );

        //ApplyJobApplicationRequestDto? GetApplicationReviewById(int applicationId);
        Task<JobApplication> ReviewApplicationAsync(int applicationId);
        //Task GetApplicationsByTechnologyIdAsync(int technologyId);

        Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId);
        Task<JobApplication?> RejectApplicationAsync(int applicationId);

        Task<JobApplication?> RejectApplicationAsync(int applicationId, string? remark);
        //Task<JobApplication?> SendExamLinkAsync(int applicationId, string examLink);

        Task<JobApplication?> SyncScoreAsync(int applicationId);
        Task<JobApplication?> SendExamLinkAsync(int id, string link);



    }
}
