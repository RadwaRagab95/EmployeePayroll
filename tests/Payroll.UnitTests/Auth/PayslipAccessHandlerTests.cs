using Microsoft.AspNetCore.Authorization;
using Payroll.Api.Authorization;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Payroll.UnitTests.Auth
{
    public class PayslipAccessHandlerTests
    {
        private static ClaimsPrincipal UserWith(string? role, Guid? employeeId)
        {
            var claims = new List<Claim>();

            if (role is not null)
            {
                claims.Add(new Claim("role", role));
            }

            if (employeeId is not null)
            {
                claims.Add(new Claim("employeeId", employeeId.Value.ToString()));
            }

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "test", "email", "role"));
        }

        private static async Task<bool> IsAllowed(ClaimsPrincipal user, Guid requestedEmployeeId)
        {
            var requirement = new PayslipAccessRequirement();
            var context = new AuthorizationHandlerContext([requirement], user, requestedEmployeeId);

            await new PayslipAccessHandler().HandleAsync(context);

            return context.HasSucceeded;
        }

        [Fact]
        public async Task Hr_CanViewAnyPayslip()
        {
            Assert.True(await IsAllowed(UserWith("HR", null), Guid.NewGuid()));
        }

        [Fact]
        public async Task Employee_CanViewOwnPayslip()
        {
            var employeeId = Guid.NewGuid();

            Assert.True(await IsAllowed(UserWith("Employee", employeeId), employeeId));
        }

        [Fact]
        public async Task Employee_CannotViewSomeoneElsesPayslip()
        {
            Assert.False(await IsAllowed(UserWith("Employee", Guid.NewGuid()), Guid.NewGuid()));
        }

        [Fact]
        public async Task UserWithoutRoleOrEmployeeLink_IsDenied()
        {
            Assert.False(await IsAllowed(UserWith(null, null), Guid.NewGuid()));
        }
    }
}
