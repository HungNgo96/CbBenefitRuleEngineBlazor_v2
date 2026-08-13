using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class RuleConditionGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public LogicalOperator LogicalOperator { get; set; } = LogicalOperator.And;
    public List<RuleCondition> Conditions { get; set; } = [];
    public bool NestedGroupsSupported { get; set; }
}
