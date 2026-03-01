using Microsoft.AspNetCore.Mvc;
using EmployeeLeaveManagement.Filters;

namespace EmployeeLeaveManagement.Controllers
{
    public class EmployeeController : Controller
    {
        [RoleAuthorize("Employee")]
        public IActionResult Dashboard()
        {
            return View();  
        }
    }
}