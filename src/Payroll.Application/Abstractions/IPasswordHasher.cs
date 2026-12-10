using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Abstractions
{
    public interface IPasswordHasher
    {
        string Hash(string password);

        bool Verify(string hash, string password);
    }
}
