using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.Models;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            var admin = new User
            {
                Name = "Admin",
                Email = "admin@example.com",
                Password = "admin123",
                Role = "Admin"
            };

            var employeeUser = new User
            {
                Name = "Employee",
                Email = "employee@example.com",
                Password = "emp123",
                Role = "Employee"
            };

            context.Users.AddRange(admin, employeeUser);
            context.SaveChanges();

            var employee = new Employee
            {
                UserId = employeeUser.UserId,
                Department = "IT",
                IsActive = true
            };

            context.Employees.Add(employee);
            context.SaveChanges();
        }
    }
}