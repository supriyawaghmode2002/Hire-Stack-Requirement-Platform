using ERPEmployeeManagementMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeManagementMVC.Controllers
{
    public class CandidateController : Controller
    {
        private readonly ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CandidateController(
            ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }


        public async Task<IActionResult> Dashboard()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");

            var technologies = await _context.Technologies.ToListAsync();
            return View("ApplyJob", technologies);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ApplyJob(int technologyId, IFormFile resume)
        //{
        //    var userIdStr = HttpContext.Session.GetString("UserId");
        //    if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");

        //    int userId = Convert.ToInt32(userIdStr);
        //    string resumePath = "";

        //    if (resume != null && resume.Length > 0)
        //    {
        //        string folder = Path.Combine(_environment.WebRootPath, "resumes");
        //        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        //        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(resume.FileName);
        //        string filePath = Path.Combine(folder, fileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //            await resume.CopyToAsync(stream);

        //        resumePath = "/resumes/" + fileName;
        //    }

        //    var jobApplication = new JobApplication
        //    {
        //        UserId = userId,
        //        TechnologyId = technologyId,
        //        ResumePath = resumePath,
        //        AppliedOn = DateTime.Now,
        //        Status = "Applied"
        //    };

        //    _context.JobApplications.Add(jobApplication);
        //    await _context.SaveChangesAsync();

        //    TempData["Success"] = "Job Applied Successfully!";
        //    return RedirectToAction("MyApplications");
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyMultipleJobs(List<int> technologyIds, IFormFile resume)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(userIdStr);

            string resumePath = "";

            // Resume Upload
            if (resume != null && resume.Length > 0)
            {
                string folder = Path.Combine(_environment.WebRootPath, "resumes");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(resume.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await resume.CopyToAsync(stream);
                }

                resumePath = "/resumes/" + fileName;
            }

            // Multiple Technologies Apply
            if (technologyIds != null && technologyIds.Count > 0)
            {
                foreach (var techId in technologyIds)
                {
                    var jobApplication = new JobApplication
                    {
                        UserId = userId,
                        TechnologyId = techId,
                        ResumePath = resumePath,
                        AppliedOn = DateTime.Now,
                        Status = "Applied"
                    };

                    _context.JobApplications.Add(jobApplication);
                }

                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Jobs Applied Successfully!";
            return RedirectToAction("MyApplications");
        }


        //public IActionResult MyApplications()
        //{
        //    var applications = _context.JobApplications
        //        .Include(a => a.User)
        //        .Include(a => a.Technology)
        //        .Select(a => new JobApplicationViewModel
        //        {
        //            JobApplicationId = a.JobApplicationId,
        //            UserFullName = a.User != null ? a.User.FullName ?? "Unknown" : "Unknown",
        //            UserEmail = a.User != null ? a.User.Email ?? "-" : "-",
        //            TechnologyName = a.Technology != null ? a.Technology.TechnologyName ?? "-" : "-",
        //            ExamScore = a.ExamScore,
        //            Status = a.Status ?? "Pending",
        //            AppliedOn = a.AppliedOn,
        //            ExamCompletedOn = a.ExamCompletedOn
        //        })
        //        .ToList();

        //    return View(applications);
        //}

        public IActionResult MyApplications()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(userIdStr);

            var applications = _context.JobApplications
                .Where(a => a.UserId == userId)
                .Select(a => new JobApplicationViewModel
                {
                    JobApplicationId = a.JobApplicationId,

                    UserFullName = a.User.FullName,
                    UserEmail = a.User.Email,
                    TechnologyName = a.Technology.TechnologyName,
                    Status = a.Status,
                    AppliedOn = a.AppliedOn,
                    ResumePath = a.ResumePath
                })
                .ToList();

            return View(applications);
        }
        public IActionResult Details(int id)
        {
            var jobApp = _context.JobApplications
                .Include(j => j.Technology)
                .Include(j => j.User)
                .FirstOrDefault(j => j.JobApplicationId == id);

            if (jobApp == null) return NotFound();

            var application = new Application
            {
                Id = jobApp.JobApplicationId,
                UserId = jobApp.UserId.ToString(),
                TechnologyId = jobApp.TechnologyId,
                ResumePath = jobApp.ResumePath ?? "",
                AppliedOn = jobApp.AppliedOn ?? DateTime.Now,
                Technology = jobApp.Technology ?? new Technology(),
                User = jobApp.User ?? new User()
            };

            return View(application);
        }


        //public IActionResult ViewApplication()
        //{
        //    var applications = _context.JobApplications
        //                               .Include(j => j.Technology)
        //                               .ToList();
        //    return View("ViewApplication", applications);
        //}

        public IActionResult ViewApplication()
        {
            var applications = _context.JobApplications
                .Include(j => j.User)
                .Include(j => j.Technology)
                .Select(j => new JobApplicationViewModel
                {
                    JobApplicationId = j.JobApplicationId,
                    UserFullName = j.User.FullName,
                    UserEmail = j.User.Email,
                    TechnologyName = j.Technology.TechnologyName,
                    ExamScore = j.ExamScore,
                    Status = j.Status,
                    AppliedOn = j.AppliedOn,
                    ExamCompletedOn = j.ExamCompletedOn,
                    ResumePath = j.ResumePath
                })
                .ToList();

            return View("ViewApplication", applications);
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var candidate = _context.Candidates.Find(id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                _context.SaveChanges();
            }
            return RedirectToAction("Applications"); 
        }
    }
}