using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Common
{
    public sealed class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
