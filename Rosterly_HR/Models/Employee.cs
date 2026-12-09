using System;

namespace Rosterly_HR.Models
{
    
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string JobTitle { get; set; }
        public int DepartmentId { get; set; }
        public DateTime HireDate { get; set; }
        public decimal MonthlySalary { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public string Status { get; set; }            // "Pending", "Active" or "Inactive"
    }
}