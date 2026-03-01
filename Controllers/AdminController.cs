using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Dashboard
    public async Task<IActionResult> Dashboard()
    {
        ViewBag.TotalEmployees = await _context.Employees.CountAsync();
        ViewBag.TotalLeaves = await _context.LeaveRequests.CountAsync();
        ViewBag.PendingLeaves = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Pending");
        ViewBag.ApprovedLeaves = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Approved");

        return View();
    }

    // 1️⃣ Manage Employees
    public async Task<IActionResult> ManageEmployees()
    {
        var employees = await _context.Employees
                                            .Include(e => e.User)
                                            .Include(e => e.LeaveRequests)
                                            .ToListAsync();

        return View(employees);
    }


    public async Task<IActionResult> LeaveRequests()
    {
        var requests = await _context.LeaveRequests
            .Include(l => l.Employee)
            .ThenInclude(e => e.User)
            .ToListAsync();

        return View(requests);
    }


    public async Task<IActionResult> Approve(int id)
    {
        var leave = await _context.LeaveRequests.FindAsync(id);

        var adminUserId = HttpContext.Session.GetInt32("UserId");

        if (leave != null)
        {
            leave.Status = "Approved";
            leave.ReviewedBy = adminUserId;
            leave.ReviewedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("LeaveRequests");
    }
    public async Task<IActionResult> Reject(int id)
    {
        var leave = await _context.LeaveRequests.FindAsync(id);

        var adminUserId = HttpContext.Session.GetInt32("UserId");

        if (leave != null)
        {
            leave.Status = "Rejected";
            leave.ReviewedBy = adminUserId;
            leave.ReviewedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("LeaveRequests");
    }


    public async Task<IActionResult> Reports()
    {
        ViewBag.Total = await _context.LeaveRequests.CountAsync();
        ViewBag.Pending = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Pending");
        ViewBag.Approved = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Approved");

        return View();
    }

    public IActionResult AddEmployee()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddEmployee(User user, string department)
    {
        if (!ModelState.IsValid)
            return View();

        user.Role = "Employee";

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var employee = new Employee
        {
            UserId = user.UserId,
            Department = department,
            IsActive = true
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction("ManageEmployees");
    }

    public async Task<IActionResult> EditEmployee(int id)
    {
        var employee = await _context.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.EmployeeId == id);

        if (employee == null)
            return NotFound();

        return View(employee);
    }

    [HttpPost]
    public async Task<IActionResult> EditEmployee(Employee model)
    {
        var employee = await _context.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.EmployeeId == model.EmployeeId);

        if (employee == null)
            return NotFound();

        employee.Department = model.Department;

        await _context.SaveChangesAsync();

        return RedirectToAction("ManageEmployees");
    }

    public async Task<IActionResult> ToggleStatus(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee != null)
        {
            employee.IsActive = !employee.IsActive;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("ManageEmployees");
    }
}