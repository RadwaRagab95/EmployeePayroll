using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests
{
    public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
