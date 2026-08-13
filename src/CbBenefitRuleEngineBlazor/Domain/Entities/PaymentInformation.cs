namespace CbBenefitRuleEngineBlazor.Domain.Entities;

public sealed class PaymentInformation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public Guid? ConditionGroupId { get; set; }
    public List<Guid> ConditionGroupIds { get; set; } = [];
    public string ConditionGroup { get; set; } = string.Empty;

    public string? OrganizationCompany { get; set; }
    public string? OrganizationLegalEntity { get; set; }
    public string? OrganizationBusinessUnit { get; set; }
    public string? OrganizationDivision { get; set; }
    public string? OrganizationDepartment { get; set; }
    public string? OrganizationPayGroup { get; set; }

    public string PaymentMethod { get; set; } = "On-cycle";
    public string Method
    {
        get => PaymentMethod;
        set => PaymentMethod = value;
    }

    public string? PayrollSubPeriod { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public DateOnly? StartDate
    {
        get => FromDate;
        set => FromDate = value;
    }

    public DateOnly? EndDate
    {
        get => ToDate;
        set => ToDate = value;
    }
    public bool IsRecurring { get; set; }
    public string? Frequency { get; set; }
    public string? RecurrenceRule { get; set; }
    public string? Company
    {
        get => OrganizationCompany;
        set => OrganizationCompany = value;
    }

    public string? LegalEntity
    {
        get => OrganizationLegalEntity;
        set => OrganizationLegalEntity = value;
    }

    public string? BusinessUnit
    {
        get => OrganizationBusinessUnit;
        set => OrganizationBusinessUnit = value;
    }

    public string? Division
    {
        get => OrganizationDivision;
        set => OrganizationDivision = value;
    }

    public string? Department
    {
        get => OrganizationDepartment;
        set => OrganizationDepartment = value;
    }

    public string? PayGroup
    {
        get => OrganizationPayGroup;
        set => OrganizationPayGroup = value;
    }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string UpdatedBy { get; set; } = "System User";

    public string? OrganizationScopeKey => string.Join("|", new[]
    {
        OrganizationCompany, OrganizationLegalEntity, OrganizationBusinessUnit,
        OrganizationDivision, OrganizationDepartment, OrganizationPayGroup
    }.Select(value => value?.Trim().ToUpperInvariant() ?? string.Empty));
}
