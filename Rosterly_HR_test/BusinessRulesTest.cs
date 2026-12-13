using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rosterly_HR.Services;

namespace Rosterly_HR.Tests
{
    [TestClass]
    public sealed class BusinessRulesTests
    {
        // TC01: Monday to Friday is five working days.
        [TestMethod]
        public void WorkingDays_MondayToFriday_ReturnsFive()
        {
            int days = BusinessRules.WorkingDays(new DateTime(2026, 11, 23), new DateTime(2026, 11, 27));
            Assert.AreEqual(5, days);
        }

        // TC02: Saturday and Sunday are not working days.
        [TestMethod]
        public void WorkingDays_SaturdayAndSunday_ReturnsZero()
        {
            int days = BusinessRules.WorkingDays(new DateTime(2026, 11, 28), new DateTime(2026, 11, 29));
            Assert.AreEqual(0, days);
        }

        // TC03: checik in time test
        [TestMethod]
        public void LateMinutes_CheckInAt0915_ReturnsZero()
        {
            Assert.AreEqual(0, BusinessRules.LateMinutes(new TimeSpan(9, 15, 0)));
        }

        // TC04: check in time in late 
        [TestMethod]
        public void LateMinutes_CheckInAt0916_ReturnsSixteen()
        {
            Assert.AreEqual(16, BusinessRules.LateMinutes(new TimeSpan(9, 16, 0)));
        }

        // TC05: overtime test - 9.5 hours worked is 1.5 hours of overtime.
        [TestMethod]
        public void OvertimeHours_NineAndHalfHourDay_ReturnsOneAndHalf()
        {
            double hours = BusinessRules.OvertimeHours(new TimeSpan(9, 0, 0), new TimeSpan(18, 30, 0));
            Assert.AreEqual(1.5, hours, 0.0001);
        }

        // TC06: 12,000 divided by 208, rounded to two decimals.
        [TestMethod]
        public void HourlyRate_TwelveThousandSalary_ReturnsFiftySevenPointSixtyNine()
        {
            Assert.AreEqual(57.69m, Math.Round(BusinessRules.HourlyRate(12000m), 2));
        }

        // TC07: an email without an @ sign is refused.
        [TestMethod]
        public void IsValidEmail_MissingAtSign_ReturnsFalse()
        {
            Assert.IsFalse(BusinessRules.IsValidEmail("priya.example.com"));
        }

       
    }
}