using Payroll.Application.Abstractions;
using Payroll.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public sealed class UserRepository(PayrollDbContext context) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
            context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }
}
