using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rosterly_HR.Services;

namespace Rosterly_HR.Tests
{
    [TestClass]
    public sealed class PayrollCalculatorTests
    {
        // TC11: the worked example. Salary 7,000, one overtime hour, 20 minutes late.
        [TestMethod]
        public void Calculate_PriyaNovember2026_NetPayIs7030Point85()
        {
            PayrollResult pay = PayrollCalculator.Calculate(7000m, 1.0, 20);

            Assert.AreEqual(42.07m, pay.OvertimePay);
            Assert.AreEqual(11.22m, pay.LateDeduction);
            Assert.AreEqual(7030.85m, pay.NetPay);
        }
    }
}