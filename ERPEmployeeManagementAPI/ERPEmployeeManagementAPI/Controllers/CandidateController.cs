using ERPEmployeeManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/candidate")]
public class CandidateController : ControllerBase
{
    private readonly IJobApplicationService _jobApplicationService;

    // 👇 constructor injection (MANDATORY)
    public CandidateController(IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;
    }


    [HttpGet("applications")]
    public async Task<IActionResult> GetAllApplications()
    {
        var applications = await _jobApplicationService.GetAllApplicationsAsync();
        return Ok(applications);
    }

    [HttpGet("application/review/{applicationId}")]

    public async Task<IActionResult> ReviewApplication(int applicationId)
    {
        var application = await _jobApplicationService
            .ReviewApplicationAsync(applicationId);

        if (application == null)
            return NotFound(new { message = "Application not found" });

        return Ok(application);
    }

}