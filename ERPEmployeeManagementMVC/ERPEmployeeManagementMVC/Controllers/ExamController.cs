using Microsoft.AspNetCore.Mvc;
using ERPEmployeeManagementMVC.Models;

public class ExamController : Controller
{

    private readonly ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext _context;


    public ExamController(
        ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext context)
    {
        _context = context;

    }



    public IActionResult Start(int id)
    {
        var application = _context.JobApplications
            .FirstOrDefault(x => x.JobApplicationId == id);

        if (application == null)
            return NotFound();

        return View(application);
    }
}