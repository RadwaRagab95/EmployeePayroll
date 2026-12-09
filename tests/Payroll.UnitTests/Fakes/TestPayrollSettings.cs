using Payroll.Application.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public static class TestPayrollSettings
    {
        public static PayrollSettings Create() => new()
        {
            Allowances =
            [
                new NamedAmountSetting { Name = "Transport", Amount = 500m },
            new NamedAmountSetting { Name = "Housing", Amount = 1_500m }
            ],
            TaxBrackets =
            [
                new TaxBracketSetting { UpTo = 5_000m, Rate = 0m },
            new TaxBracketSetting { UpTo = 15_000m, Rate = 0.10m },
            new TaxBracketSetting { Rate = 0.20m }
            ],
            SocialInsurance = new SocialInsuranceSetting { Rate = 0.10m, MaxInsurableSalary = 8_000m }
        };
    }
}
