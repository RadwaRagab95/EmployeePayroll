using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application
{
    public sealed record EmployeeRequest(
      string? FullName,
      string? Email,
      string? JobTitle,
      string? Department,
      DateOnly? HireDate,
      decimal BaseMonthlySalary,
      EmployeeStatus Status);
}
