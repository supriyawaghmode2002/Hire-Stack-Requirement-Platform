using ERPEmployeeAPI.Services.Interfaces;
using ERPEmployeeManagementAPI.DTOs;
using ERPEmployeeManagementAPI.Services.Implementations;
using ERPEmployeeManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPEmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/hr")]
    [Authorize(Roles = "HR,Candidate")]
    public class HrController : ControllerBase
    {
        private readonly ITechnologyService _technologyService;
        private readonly IJobApplicationService _jobApplicationService;

        public HrController(ITechnologyService technologyService, IJobApplicationService jobApplicationService)
        {
            _technologyService = technologyService;
            _jobApplicationService = jobApplicationService;
            _jobApplicationService = jobApplicationService;
        }

        // 🔹 GET ALL Technologies
        [Authorize]
        [HttpGet("technologies")]
        public async Task<IActionResult> GetAllTechnologies()
        {
            var technologies = await _technologyService.GetAllAsync();
            return Ok(technologies);
        }




        // 🔥 POST: api/hr/applications
        [HttpGet("applications/{technologyId}")]
        public async Task<IActionResult> GetApplicationsByTechnology(int technologyId)
        {
            if (technologyId <= 0)
                return BadRequest("Invalid Technology Id");

            var applications = await _jobApplicationService
                .GetApplicationsByTechnologyIdAsync(technologyId);

            if (applications == null || !applications.Any())
                return NotFound("No applications found");

            return Ok(applications);
        }


        [HttpGet("review/{applicationId}")]
        public async Task<IActionResult> ReviewApplication(int applicationId)
        {
            if (applicationId <= 0)
                return BadRequest("Invalid Application Id");

            var result = await _jobApplicationService
                .ReviewApplicationAsync(applicationId);

            if (result == null)
                return NotFound("Application not found");

            return Ok(result);
        }



        [HttpPost("review")]
        public async Task<IActionResult> ReviewApplication([FromBody] ReviewApplicationRequestDto request)
        {
            if (request.ApplicationId <= 0)
                return BadRequest("Invalid Application Id");

            var result = await _jobApplicationService
                .ReviewApplicationAsync(request.ApplicationId);

            if (result == null)
                return NotFound("Application not found");

            return Ok(new
            {
                message = "Application reviewed successfully",
                data = result
            });


        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectApplication([FromBody] RejectApplicationRequestDto request)
        {
            if (request.ApplicationId <= 0)
                return BadRequest("Invalid Application Id");

            var result = await _jobApplicationService
                .RejectApplicationAsync(request.ApplicationId, request.Remark);

            if (result == null)
                return NotFound("Application not found");

            return Ok(new
            {
                message = "Application rejected successfully",
                data = result
            });
        }
        [HttpPost("send-exam-link")]
        public async Task<IActionResult> SendExamLink(
            SendExamLinkRequestDto dto)
        {
            var result = await _jobApplicationService
                .SendExamLinkAsync(dto.ApplicationId, dto.ExamLink);

            if (result == null)
                return NotFound("Application not found");

            return Ok("Exam link sent");
        }


        [HttpPost("sync-score")]
        public async Task<IActionResult> SyncScore([FromBody] ReviewApplicationRequestDto request)
        {
            if (request.ApplicationId <= 0)
                return BadRequest("Invalid Application Id");

            var result = await _jobApplicationService
                .SyncScoreAsync(request.ApplicationId);

            if (result == null)
                return NotFound("Application not found");

            return Ok(result);
        }




    }
}
