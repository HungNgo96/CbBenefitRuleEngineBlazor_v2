using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class EmployeeBenefit
{
    public Guid Id { get; init; }
    public string EmployeeId { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public DateOnly? DateOfBirth { get; init; }
    public string? Company { get; init; }
    public string? Department { get; init; }
    public string? Position { get; init; }
    public string? EmployeeGroup { get; init; }
    public string Type { get; init; } = "Benefit";
    public string ElementCode { get; init; } = string.Empty;
    public string Element { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "VND";
    public string ValueType { get; init; } = "Cash";
    public bool HaveDecision { get; init; }
    public string? Note { get; init; }
    public DateOnly? EffectiveStartDate { get; init; }
    public DateOnly? EffectiveEndDate { get; init; }
    public RecordStatus Status { get; init; } = RecordStatus.Active;
}

public sealed class EmployeeBenefitDetailModel
{
    public Employee Employee { get; init; } = new();
    public IReadOnlyList<EmployeeBenefit> Benefits { get; init; } = Array.Empty<EmployeeBenefit>();
    public IReadOnlyList<EmployeeBenefitAttribute> Attributes { get; init; } = Array.Empty<EmployeeBenefitAttribute>();
    public IReadOnlyList<EmployeeBenefitTrendPoint> Trend { get; init; } = Array.Empty<EmployeeBenefitTrendPoint>();
    public decimal TotalCash => Benefits.Where(item => item.ValueType == "Cash").Sum(item => item.Amount);
    public decimal TotalNonCash => Benefits.Where(item => item.ValueType == "Non-Cash").Sum(item => item.Amount);
    public decimal TotalReward => TotalCash + TotalNonCash;
    public int NonQuantifiableCount => Benefits.Count(item => item.ValueType == "Non-Quantifiable");
}

public sealed record EmployeeBenefitTrendPoint(string Period, decimal Cash, decimal NonCash);
