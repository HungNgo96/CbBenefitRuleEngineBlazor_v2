using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class ParameterDefinition
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ExternalSource { get; init; }
    public DateOnly? EffectiveFrom { get; init; }
    public string? DataCategory { get; init; }
    public ParameterDataType? DataType { get; init; }
    public bool IsReferenced { get; init; }
    public RecordStatus Status { get; init; } = RecordStatus.Active;
}
