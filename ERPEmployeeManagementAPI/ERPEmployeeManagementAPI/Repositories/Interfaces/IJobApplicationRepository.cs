using ERPEmployeeManagementAPI.Models;

namespace ERPEmployeeManagementAPI.Repositories.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<List<JobApplication>> GetAllApplicationsAsync();

        Task<JobApplication?> ReviewApplicationAsync(int applicationId);

        Task<JobApplication?> ReviewApplicationAsync(
            int applicationId,
            int technologyId,
            string resumePath
        );

        Task<JobApplication> ApplyAsync(JobApplication application);

        Task<List<JobApplication>> GetApplicationsByTechnologyIdAsync(int technologyId);

        Task<JobApplication?> RejectApplicationAsync(int applicationId);

        Task<JobApplication?> RejectApplicationAsync(int applicationId, string? remark);

        Task<JobApplication?> GetApplicationByIdAsync(int applicationId);

        Task SaveAsync();



    }


}
