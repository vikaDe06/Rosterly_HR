using System;

namespace Rosterly_HR.Models
{
    
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public string LeaveType { get; set; }         // "Annual", "Sick", "Unpaid" or "Emergency"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int WorkingDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }            // "Pending", "Approved", "Rejected" or "Cancelled"
        public int? ReviewedByAdminId { get; set; }
        public string ReviewNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}