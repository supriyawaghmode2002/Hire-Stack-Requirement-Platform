using Microsoft.AspNetCore.Mvc;

namespace Montcrest.Web.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult LeaveApplications()
        {
            return View();
        }
    }
}