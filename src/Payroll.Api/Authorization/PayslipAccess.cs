using Microsoft.AspNetCore.Authorization;
using Payroll.Domain.Users;
using System.Security.Claims;

namespace Payroll.Api.Authorization
{
    public sealed class PayslipAccessRequirement : IAuthorizationRequirement;

    /// <summary>HR can see any payslip; an employee can only see the one that belongs to the linked employee record.</summary>
    public sealed class PayslipAccessHandler : AuthorizationHandler<PayslipAccessRequirement, Guid>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PayslipAccessRequirement requirement, Guid employeeId)
        {
            var isHr = context.User.IsInRole(UserRole.HR.ToString());
            var ownsPayslip = context.User.FindFirstValue("employeeId") == employeeId.ToString();

            if (isHr || ownsPayslip)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
