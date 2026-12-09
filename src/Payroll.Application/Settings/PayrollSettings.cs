using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Settings
{
    public sealed class PayrollSettings
    {
        public const string SectionName = "Payroll";

        public List<NamedAmountSetting> Allowances { get; set; } = [];
        public List<TaxBracketSetting> TaxBrackets { get; set; } = [];
        public SocialInsuranceSetting SocialInsurance { get; set; } = new();
        public List<NamedAmountSetting> OtherDeductions { get; set; } = [];
    }

    public sealed class NamedAmountSetting
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public sealed class TaxBracketSetting
    {
        public decimal? UpTo { get; set; }
        public decimal Rate { get; set; }
    }

    public sealed class SocialInsuranceSetting
    {
        public decimal Rate { get; set; }
        public decimal? MaxInsurableSalary { get; set; }
    }
}
