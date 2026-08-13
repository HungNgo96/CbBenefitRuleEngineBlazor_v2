namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class RulePrioritySet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string MatchStrategy { get; set; } = "FirstMatch";
    public List<RulePriorityEntry> Details { get; set; } = [];
    public string? Note { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string UpdatedBy { get; set; } = "System User";

    public string Strategy
    {
        get => MatchStrategy;
        set => MatchStrategy = value;
    }

    public List<RulePriorityEntry> Rules
    {
        get => Details;
        set => Details = value;
    }

    public List<RulePriorityEntry> PriorityRules
    {
        get => Details;
        set => Details = value;
    }
}

public sealed class RulePriorityEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? RuleId { get; set; }
    public string Rule { get; set; } = string.Empty;
    public string RuleName
    {
        get => Rule;
        set => Rule = value;
    }

    public string RuleCode
    {
        get => Rule;
        set => Rule = value;
    }

    public int Priority { get; set; }
}
