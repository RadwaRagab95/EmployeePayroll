using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Abstractions
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    }
}
