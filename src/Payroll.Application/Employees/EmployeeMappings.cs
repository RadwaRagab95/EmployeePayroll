using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Employees
{
    public static class EmployeeMappings
    {
        public static EmployeeDto ToDto(this Employee employee) => new(
            employee.Id,
            employee.FullName,
            employee.Email,
            employee.JobTitle,
            employee.Department,
            employee.HireDate ?? DateOnly.MinValue,
            employee.BaseMonthlySalary,
            employee.Status);
    }
}
