using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Auth
{
    public sealed record LoginRequest(string? Email, string? Password);

    public sealed record LoginResponse(
        string Token,
        DateTimeOffset ExpiresAt,
        string Email,
        string Role,
        Guid? EmployeeId);
}
