using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rosterly_HR.Models;

namespace Rosterly_HR.Tests
{
    [TestClass]
    public sealed class SessionTests
    {
        // TC10: an employee is not treated as an administrator.
        [TestMethod]
        public void IsAdmin_EmployeeUser_ReturnsFalse()
        {
            Session.CurrentUser = new User { Role = "Employee", EmployeeId = 3 };
            Assert.IsFalse(Session.IsAdmin());
        }
    }
}
