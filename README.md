# Employee Leave Management System

A role-based Leave Management System built using ASP.NET Core MVC and Entity Framework Core.

---

## 🚀 Tech Stack

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- Bootstrap 5

---

## 👨‍💼 Features

### Admin
- Add / Edit / Deactivate Employees
- View all Leave Requests
- Approve / Reject Leaves
- Dashboard with Leave Statistics
- Leave Audit Tracking (ReviewedBy, ReviewedAt)

### Employee
- Apply for Leave
- Date Validation & Overlapping Check
- View Leave History
- Track Leave Status

---

## 🔐 Default Login Credentials

### Admin
Email: admin@example.com  
Password: admin123  

### Employee
Email: employee@example.com  
Password: emp123  

---

## ⚙️ Setup Instructions

1. Clone the repository

2. Update the connection string in **appsettings.json**

3. Setup the database

Option 1 (Recommended)
Run the SQL script:

Database/DatabaseScript.sql

Option 2
Use Entity Framework migrations:

Update-Database

4. Run the application

Default users are auto-seeded on first run.

## 📌 Project Highlights

- Role-based authorization
- Clean MVC architecture
- Async EF Core usage
- Business validation logic
- Professional dashboard UI
