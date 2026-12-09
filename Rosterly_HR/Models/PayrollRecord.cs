namespace Rosterly_HR.Models
{
    
    public class PayrollRecord
    {
        public int PayrollRecordId { get; set; }
        public int EmployeeId { get; set; }
        public int PayYear { get; set; }
        public int PayMonth { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimePay { get; set; }
        public int LateMinutes { get; set; }
        public decimal LateDeduction { get; set; }
        public decimal NetSalary { get; set; }
    }
}