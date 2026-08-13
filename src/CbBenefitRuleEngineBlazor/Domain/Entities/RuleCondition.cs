using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class RuleCondition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CriterionCode { get; set; } = string.Empty;
    public string CriterionName { get; set; } = string.Empty;
    public string Source { get; set; } = "system";
    public ConditionOperator Operator { get; set; } = ConditionOperator.Equals;
    public string Value { get; set; } = string.Empty;
}
