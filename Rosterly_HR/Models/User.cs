using System;

namespace Rosterly_HR.Models
{
    
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }              // HRAdmin or Employee
        public int? EmployeeId { get; set; }          // empty for HR admins
        public int? AdminId { get; set; }             // empty for employees
        public int FailedAttempts { get; set; }
        public DateTime? LockedUntil { get; set; }    // empty when the account is not locked
    }
}