using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Common
{
    public sealed class InvalidCredentialsException() : Exception("Invalid email or password.");
}
