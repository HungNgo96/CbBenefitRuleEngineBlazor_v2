namespace CbBenefitRuleEngineBlazor.Domain.Enums;

public enum RuleStatus
{
    Draft,
    Active,
    Deleted
}

public enum ConditionOperator
{
    In,
    Equals
}

public enum LogicalOperator
{
    And,
    Or
}
