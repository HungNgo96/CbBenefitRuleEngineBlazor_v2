using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class EmployeeBenefitAttribute
{
    public Guid Id { get; init; }
    public string EmployeeId { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public string ParameterCode { get; init; } = string.Empty;
    public string ParameterName { get; init; } = string.Empty;
    public ParameterDataType DataType { get; init; } = ParameterDataType.Text;
    public string Value { get; init; } = string.Empty;
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? Note { get; init; }
    public RecordStatus Status { get; init; } = RecordStatus.Active;
}
