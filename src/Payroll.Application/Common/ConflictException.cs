using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Common
{
    public sealed class ConflictException(string message) : Exception(message);
}
