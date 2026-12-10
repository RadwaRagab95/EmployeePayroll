using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Abstractions
{
    public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

    public interface ITokenGenerator
    {
        AccessToken Generate(User user);
    }
}
