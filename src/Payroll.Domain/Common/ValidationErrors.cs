using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Common
{
    internal sealed class ValidationErrors
    {
        private readonly Dictionary<string, List<string>> _errors = new();

        public void Add(string field, string message)
        {
            if (!_errors.TryGetValue(field, out var messages))
            {
                messages = [];
                _errors[field] = messages;
            }

            messages.Add(message);
        }

        public void ThrowIfAny()
        {
            if (_errors.Count == 0)
            {
                return;
            }

            throw new DomainValidationException(
                _errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray()));
        }
    }
}
