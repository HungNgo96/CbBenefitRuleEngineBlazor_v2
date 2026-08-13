using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class Employee
{
    public Guid Id { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string? EmployeeId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public DateOnly? DateOfBirth { get; init; }
    public string? Account { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? NationalId { get; init; }
    public string? Company { get; init; }
    public string? Department { get; init; }
    public string? Position { get; init; }
    public string? EmploymentStatus { get; init; }
    public RecordStatus Status { get; init; } = RecordStatus.Active;
}
