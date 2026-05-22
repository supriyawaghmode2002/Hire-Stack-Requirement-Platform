using ERPEmployeeManagementmvc.Models;
using ERPEmployeeManagementMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;

namespace ERPEmployeeManagementMVC.Controllers
{
    
    public class HrController : Controller
    {
        private readonly ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpClientFactory _httpClientFactory;

        public HrController(
            ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext context,
            IWebHostEnvironment environment, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _environment = environment;
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Dashboard() => View(); // Views/Hr/Dashboard.cshtml


        // GET: /Hr/Applications
        public IActionResult Applications()
        {
            try
            {
                // Map JobApplication entities to JobApplicationViewModel
                var applications = _context.JobApplications
                    .Select(a => new JobApplicationViewModel
                    {
                        JobApplicationId = a.JobApplicationId,
                        UserFullName = a.User != null ? a.User.FullName : "Unknown",
                        UserEmail = a.User != null ? a.User.Email : "-",
                        TechnologyName = a.Technology != null ? a.Technology.TechnologyName : "-",
                        ExamScore = a.ExamScore,
                        Status = a.Status ?? "Pending",
                        AppliedOn = a.AppliedOn,
                        ExamCompletedOn = a.ExamCompletedOn
                    })
                    .ToList();

                return View(applications);  // View expects List<JobApplicationViewModel>
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                // Return empty list to avoid crashing
                return View(new List<JobApplicationViewModel>());
            }
        }

        //public IActionResult Approve(int id)
        //{
        //    var app = _context.JobApplications
        //        .Include(x => x.User)
        //        .FirstOrDefault(x => x.JobApplicationId == id);

        //    if (app == null) return NotFound();

        //    app.Status = "Approved";
        //    _context.SaveChanges();

        //    if (!string.IsNullOrEmpty(app.User?.Email))
        //        SendExamEmail(app.User.Email);

        //    return RedirectToAction("Applications");
        //}

        public IActionResult Reject(int id)
        {
            var app = _context.JobApplications.Find(id);
            if (app == null) return NotFound();

            app.Status = "Rejected";
            _context.SaveChanges();

            return RedirectToAction("Applications");
        }

        //private void SendExamEmail(string email)
        //{
        //    try
        //    {
        //        var message = new MailMessage();
        //        message.To.Add(email);
        //        message.Subject = "Exam Link - ERP System";
        //        message.Body = "Click here to start your exam: https://localhost:5001/Exam/Start";
        //        message.From = new MailAddress("supriyawaghmode2002@gmail.com");

        //        using var smtp = new SmtpClient("smtp.gmail.com", 587);
        //        smtp.Credentials = new System.Net.NetworkCredential("supriyawaghmode2002@gmail.com", "lubd qmnl mzkl mqxh");
        //        smtp.EnableSsl = true;
        //        smtp.Send(message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Email send failed: " + ex.Message);
        //    }
        //}

        public IActionResult Technologies()
        {
            var technologies = _context.Technologies.ToList();
            return View(technologies);
        }

        public IActionResult CreateTechnology()
        {
            return View();
        }

        // POST: Hr/CreateTechnology
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTechnology(Technology technology)
        {
            if (ModelState.IsValid)
            {
                _context.Technologies.Add(technology);
                _context.SaveChanges();
                return RedirectToAction("Technologies");
            }
            return View(technology);
        }


       
        // GET: /Hr/Details/1



        public IActionResult Details(int id)
        {
            // 1️⃣ FIRST declare application
            var application = _context.JobApplications
                .Include(a => a.User)
                .Include(a => a.Technology)
                .FirstOrDefault(a => a.JobApplicationId == id);

            if (application == null)
                return NotFound();

            // 2️⃣ THEN create ViewModel
            var model = new JobApplicationViewModel
            {
                JobApplicationId = application.JobApplicationId,
                UserFullName = application.User.FullName,
                UserEmail = application.User.Email,
                TechnologyName = application.Technology.TechnologyName,
                Status = application.Status,
                ExamScore = application.ExamScore,
                AppliedOn = application.AppliedOn,
                ExamCompletedOn = application.ExamCompletedOn,
                ResumePath = application.ResumePath   
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var application = _context.JobApplications
                .FirstOrDefault(a => a.JobApplicationId == id);

            if (application == null)
                return NotFound();

            application.Status = status;
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = id });
        }


        //public IActionResult ConductExam(int id)
        //{
        //    var application = _context.JobApplications
        //        .Include(x => x.User)
        //        .FirstOrDefault(x => x.JobApplicationId == id);

        //    if (application == null)
        //        return NotFound();

        //    application.ExamLink = "https://docs.google.com/forms/d/e/1FAIpQLSdAdciaEH7uzsDEn7S8hvvFi6J3ZXNQ-OWa_8Y0vskgkLGEoA/viewform" + id;
        //    application.ExamSetOn = DateTime.Now;

        //    _context.SaveChanges();



        //    return RedirectToAction("Applications");
        //}


        // ==========================
        // Conduct Exam
        // ==========================
        


        public IActionResult ConductExam(int id)
        {
            var application = _context.JobApplications
                .Include(x => x.User)
                .FirstOrDefault(x => x.JobApplicationId == id);

            if (application == null)
                return NotFound();

            // ✅ Same link for all candidates
            string examLink = "https://docs.google.com/forms/d/e/1FAIpQLSdAdciaEH7uzsDEn7S8hvvFi6J3ZXNQ-OWa_8Y0vskgkLGEoA/viewform";

            application.ExamLink = examLink;
            application.ExamSetOn = DateTime.Now;

            _context.SaveChanges();

            SendEmail(application.User.Email, examLink);

            return RedirectToAction("Applications");
        }

        // ==========================
        // Send Email Method
        // ==========================
        private void SendEmail(string toEmail, string examLink)
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("supriyawaghmode2002@gmail.com", "lubd qmnl mzkl mqxh"),
                EnableSsl = true,
            };

            var message = new MailMessage
            {
                From = new MailAddress("supriyawaghmode2002@gmail.com"),
                Subject = "Online Exam Link",
                Body = $"Dear Candidate,<br/><br/>Please click the link below to start your exam:<br/><a href='{examLink}'>Start Exam</a>",
                IsBodyHtml = true,
            };

            message.To.Add(toEmail);

            smtpClient.Send(message);
        }

        // GET: /Hr/Index
        public IActionResult Index()
        {
            var applications = _context.JobApplications.ToList(); 
            return View(applications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var application = await _context.JobApplications.FindAsync(id);
            if (application != null)
            {
                _context.JobApplications.Remove(application);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Applications");
        }
    }
}