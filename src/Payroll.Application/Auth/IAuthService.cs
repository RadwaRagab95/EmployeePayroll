using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    }
}
