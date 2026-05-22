using ERPEmployeeManagementMVC.Models;

using Microsoft.AspNetCore.Mvc;

namespace ERPEmployeeManagementMVC.Controllers   
{
    public class EmployeeController : Controller
    {
        private readonly ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext _context;

        public EmployeeController(
            ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        //public IActionResult MyLeaves()
        //{
        //    var data = _context.LeaveRequests
        //        .Where(x => x.EmployeeId == 1)
        //        .ToList();

        //    return View(data);
        //}

        //public IActionResult ApplyLeave()
        //{
        //    return View();
        //}
    }
}