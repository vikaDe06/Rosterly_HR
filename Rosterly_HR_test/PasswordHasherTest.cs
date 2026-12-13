using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rosterly_HR.Security;

namespace Rosterly_HR.Tests
{
    [TestClass]
    public sealed class PasswordHasherTests
    {
        // TC08: the right password matches the stored hash.
        [TestMethod]
        public void Verify_CorrectPassword_ReturnsTrue()
        {
            string stored = PasswordHasher.Hash("Admin@123");
            Assert.IsTrue(PasswordHasher.Verify("Admin@123", stored));
        }

        // TC09: a wrong password does not match.
        [TestMethod]
        public void Verify_WrongPassword_ReturnsFalse()
        {
            string stored = PasswordHasher.Hash("Admin@123");
            Assert.IsFalse(PasswordHasher.Verify("Admin@124", stored));
        }
    }
}