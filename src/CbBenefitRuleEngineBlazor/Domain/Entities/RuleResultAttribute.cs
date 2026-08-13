namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class RuleResultAttribute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Attribute { get; set; } = string.Empty;
    public string DeterminationMethod { get; set; } = "Fixed value";
    public string Value { get; set; } = string.Empty;
    public string? Unit { get; set; }
}
