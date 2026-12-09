using Microsoft.AspNetCore.Mvc;
using Payroll.Application;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Application.Payslips;

namespace Payroll.Api
{
    [ApiController]
    [Route("api/employees")]
    [Produces("application/json")]
    public sealed class EmployeesController(IEmployeeService employees, IPayslipService payslips) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<EmployeeDto>>> List(
            [FromQuery] EmployeeListQuery query, CancellationToken cancellationToken) =>
            Ok(await employees.ListAsync(query, cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EmployeeDto>> Get(Guid id, CancellationToken cancellationToken) =>
            Ok(await employees.GetAsync(id, cancellationToken));

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(
            EmployeeRequest request, CancellationToken cancellationToken)
        {
            var created = await employees.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<EmployeeDto>> Update(
            Guid id, EmployeeRequest request, CancellationToken cancellationToken) =>
            Ok(await employees.UpdateAsync(id, request, cancellationToken));

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await employees.DeleteAsync(id, cancellationToken);
            return NoContent();
        }

        [HttpGet("{id:guid}/payslip")]
        public async Task<ActionResult<PayslipDto>> GetPayslip(
            Guid id, [FromQuery] string? month, CancellationToken cancellationToken) =>
            Ok(await payslips.GetAsync(id, month, cancellationToken));
    }
}
