using System;

namespace Rosterly_HR.Services
{
    
    public static class PayrollCalculator
    {
        public static PayrollResult Calculate(decimal monthlySalary, double overtimeHours, int lateMinutes)
        {
            decimal hourly = BusinessRules.HourlyRate(monthlySalary);

            PayrollResult result = new PayrollResult();
            result.OvertimePay = Math.Round((decimal)overtimeHours * hourly * BusinessRules.OvertimeMultiplier, 2);
            result.LateDeduction = Math.Round(lateMinutes / 60m * hourly, 2);
            result.NetPay = Math.Round(monthlySalary + result.OvertimePay - result.LateDeduction, 2);
            return result;
        }
    }

    
    public class PayrollResult
    {
        public decimal OvertimePay { get; set; }
        public decimal LateDeduction { get; set; }
        public decimal NetPay { get; set; }
    }
}