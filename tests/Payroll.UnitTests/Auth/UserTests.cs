using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Auth
{
    public class UserTests
    {
        [Fact]
        public void Create_NormalizesEmail()
        {
            var user = User.Create("  HR@Example.COM ", "hash", UserRole.HR, null);

            Assert.Equal("hr@example.com", user.Email);
        }

        [Fact]
        public void Create_EmployeeAccountWithoutEmployeeId_Throws()
        {
            Assert.Throws<ArgumentException>(() => User.Create("a@example.com", "hash", UserRole.Employee, null));
        }

        [Fact]
        public void Create_WithoutPasswordHash_Throws()
        {
            Assert.Throws<ArgumentException>(() => User.Create("a@example.com", " ", UserRole.HR, null));
        }
    }
}
