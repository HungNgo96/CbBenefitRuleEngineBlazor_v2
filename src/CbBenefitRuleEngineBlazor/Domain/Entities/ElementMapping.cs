using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class ElementMapping
{
    public Guid Id { get; init; }
    public string CriteriaCode { get; init; } = string.Empty;
    public string? CriteriaName { get; init; }
    public string? DataType { get; init; }
    public string? ValueType { get; init; }
    public string? Picklist { get; init; }
    public string? Module { get; init; }
    public string? Function { get; init; }
    public ParameterDataType? FreeInputDataType { get; init; }
    public string? Note { get; init; }
    public RecordStatus Status { get; init; } = RecordStatus.Active;
}
