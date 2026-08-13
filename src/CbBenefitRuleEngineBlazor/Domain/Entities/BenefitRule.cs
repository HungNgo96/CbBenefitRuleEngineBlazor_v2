using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class BenefitRule
{
    public Guid Id { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleCategory { get; set; } = "Benefit";
    public Guid? BenefitId { get; set; }
    public string BenefitCode { get; set; } = string.Empty;
    public string BenefitName { get; set; } = string.Empty;
    public BenefitType BenefitType { get; set; } = BenefitType.Cash;
    public string? Frequency { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public string? Company { get; set; }
    public string? LegalEntity { get; set; }
    public string? BusinessUnit { get; set; }
    public string? Division { get; set; }
    public string? Department { get; set; }
    public string? PayGroup { get; set; }
    public string? Owner { get; set; }
    public RuleStatus Status { get; set; } = RuleStatus.Draft;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string UpdatedBy { get; set; } = "System User";
    public RuleConditionGroup IfGroup { get; set; } = new() { Title = "Điều kiện áp dụng (IF)" };
    public bool ExclusionEnabled { get; set; }
    public RuleConditionGroup ExclusionGroup { get; set; } = new() { Title = "Trường hợp loại trừ (Exclusion)" };
    public List<RuleResultAttribute> ResultAttributes { get; set; } = [];
    public string PaymentTrigger { get; set; } = "Payroll run (placeholder)";
    public PaymentInformation? PaymentInformation { get; set; }
    public List<PaymentInformation> PaymentInformations { get; set; } = [];
}
