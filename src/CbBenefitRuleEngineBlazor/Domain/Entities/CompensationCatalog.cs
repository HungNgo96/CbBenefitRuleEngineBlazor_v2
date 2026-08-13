using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class CompensationCatalog
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? ShortName { get; init; }
    public string? LongName { get; init; }
    public string? Country { get; init; }
    public string? CashType { get; init; }
    public string? Frequency { get; init; }
    public string? EntryType { get; init; }
    public string? TaxCalculation { get; init; }
    public string? TaxAmount { get; init; }
    public string? InsuranceContribution { get; init; }
    public string? Wellbeing { get; init; }
    public string? SubWellbeing { get; init; }
    public string? BenefitUnitGroup { get; init; }
    public string? BenefitUnit { get; init; }
    public IReadOnlyList<string> Companies { get; init; } = Array.Empty<string>();
    public string? MappingType { get; init; }
    public IReadOnlyList<string> MappingElements { get; init; } = Array.Empty<string>();
    public RecordStatus Status { get; init; } = RecordStatus.Active;
    public DateOnly? EffectiveFrom { get; init; }
    public DateOnly? EffectiveTo { get; init; }
}
