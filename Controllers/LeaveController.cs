using Microsoft.AspNetCore.Mvc;
using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.Models;
using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Filters;

namespace EmployeeLeaveManagement.Controllers
{
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaveController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show Leave Form
        [RoleAuthorize("Employee")]
        public IActionResult Apply()
        {
            return View();
        }

        // Submit Leave
        [HttpPost]
        [RoleAuthorize("Employee")]
        public async Task<IActionResult> Apply(LeaveRequest model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
                return RedirectToAction("Login", "Account");

            // Date validation
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError("", "From Date cannot be greater than To Date");
                return View(model);
            }

            // Overlapping check
            bool isOverlap = await _context.LeaveRequests.AnyAsync(l =>
                l.EmployeeId == employee.EmployeeId &&
                l.Status != "Rejected" &&
                (
                    (model.FromDate >= l.FromDate && model.FromDate <= l.ToDate) ||
                    (model.ToDate >= l.FromDate && model.ToDate <= l.ToDate) ||
                    (model.FromDate <= l.FromDate && model.ToDate >= l.ToDate)
                )
            );

            if (isOverlap)
            {
                ModelState.AddModelError("", "Leave dates overlap with existing leave.");
                return View(model);
            }

            model.EmployeeId = employee.EmployeeId;
            model.Status = "Pending";
            model.CreatedAt = DateTime.Now;

            _context.LeaveRequests.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyLeaves");
        }

        // View My Leaves
        [RoleAuthorize("Employee")]
        public async Task<IActionResult> MyLeaves()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == userId);

            var leaves =await _context.LeaveRequests
                .Where(l => l.EmployeeId == employee.EmployeeId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return View(leaves);
        }
    }
}