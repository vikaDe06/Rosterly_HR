using System;

namespace Rosterly_HR.Services
{
    public static class BusinessRules
    {
        public const int HoursPerMonth = 208;          // hourly rate = monthly salary / 208
        public const int StandardDailyHours = 8;       // hours above this are overtime
        public const decimal OvertimeMultiplier = 1.25m;
        public const int AnnualLeaveDays = 30;
        public const int MinUsernameLength = 3;
        public const int MinPasswordLength = 8;
        public const int MaxFailedAttempts = 3;
        public const int LockMinutes = 15;

        public static readonly TimeSpan ShiftStart = new TimeSpan(9, 0, 0);
        public static readonly TimeSpan LateAfter = new TimeSpan(9, 15, 0);

        // Monthly salary divided by 208.
        public static decimal HourlyRate(decimal monthlySalary)
        {
            return monthlySalary / HoursPerMonth;
        }

        
        public static int WorkingDays(DateTime start, DateTime end)
        {
            int count = 0;
            DateTime day = start.Date;

            while (day <= end.Date)
            {
                if (day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday)
                {
                    count = count + 1;
                }
                day = day.AddDays(1);
            }

            return count;
        }

        // Minutes after 09:00. Only counts when the check-in is after 09:15.
        public static int LateMinutes(TimeSpan checkIn)
        {
            if (checkIn <= LateAfter)
            {
                return 0;
            }
            return (int)(checkIn - ShiftStart).TotalMinutes;
        }

        // Hours worked above 8. Returns 0 when the day was 8 hours or less.
        public static double OvertimeHours(TimeSpan checkIn, TimeSpan checkOut)
        {
            double worked = (checkOut - checkIn).TotalHours;
            if (worked <= StandardDailyHours)
            {
                return 0;
            }
            return worked - StandardDailyHours;
        }

        // A simple check: there must be an @, then a dot after it, and text after the dot.
        public static bool IsValidEmail(string email)
        {
            int at = email.IndexOf('@');
            if (at <= 0)
            {
                return false;
            }

            int dot = email.IndexOf('.', at);
            return dot > at + 1 && dot < email.Length - 1;
        }
    }
}