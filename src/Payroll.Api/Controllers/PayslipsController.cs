using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Api.Authorization;
using Payroll.Application.Payslips;
using Payroll.Domain.Users;

namespace Payroll.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/employees/{id:guid}/payslip")]
    public sealed class PayslipsController(IPayslipService payslips, IAuthorizationService authorization) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PayslipDto>> Get(
            Guid id, [FromQuery] string? month, CancellationToken cancellationToken)
        {
            var access = await authorization.AuthorizeAsync(User, id, Policies.ViewPayslip);

            if (!access.Succeeded)
            {
                return Forbid();
            }

            return Ok(await payslips.GetAsync(id, month, cancellationToken));
        }
    }
}
