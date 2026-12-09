using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Common
{
    public sealed class NotFoundException(string resource, object key)
        : Exception($"{resource} with id '{key}' was not found.");
}
