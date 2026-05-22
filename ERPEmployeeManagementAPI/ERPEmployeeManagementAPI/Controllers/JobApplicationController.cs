using ERPEmployeeManagementAPI.Models;
using ERPEmployeeManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPEmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/jobapplication")]
    [Authorize]
    public class JobApplicationController : ControllerBase
    {
        private readonly IJobApplicationService _service;
        private readonly IWebHostEnvironment _env;

        public JobApplicationController(IJobApplicationService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // ✅ APPLY JOB
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ApplyJob([FromForm] ApplyJobApplicationRequestDto model)
        {
            if (model.Resume == null || model.Resume.Length == 0)
                return BadRequest("Resume file is required");

            // 📁 resumes folder
            var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Resumes");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // unique file name
            var fileName = Guid.NewGuid() + Path.GetExtension(model.Resume.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            // save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.Resume.CopyToAsync(stream);
            }

            
            var resumePath = $"Uploads/Resumes/{fileName}";

            
            // TechnologyId = model.TechnologyId
            // ResumePath = resumePath

            return Ok(new
            {
                message = "Job application submitted successfully",
                technologyId = model.TechnologyId,
                resumePath = resumePath
            });
        }
    }
}
