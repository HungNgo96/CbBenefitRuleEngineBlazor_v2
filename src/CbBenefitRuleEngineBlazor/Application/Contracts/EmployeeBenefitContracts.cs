using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Contracts;

public sealed record EmployeeBenefitSearchQuery
{
    public string? EmployeeId { get; init; }
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public string? Account { get; init; }
    public string? Phone { get; init; }
    public string? NationalId { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;

    public EmployeeBenefitSearchQuery()
    {
    }

    public EmployeeBenefitSearchQuery(string? employeeId, string? fullName, string? email)
    {
        EmployeeId = employeeId;
        FullName = fullName;
        Email = email;
    }

    public EmployeeBenefitSearchQuery(
        string? employeeId,
        string? fullName,
        string? email,
        string? phone,
        string? nationalId,
        DateOnly? dateOfBirth,
        int page = 1,
        int pageSize = 25)
        : this(employeeId, fullName, email)
    {
        Phone = phone;
        NationalId = nationalId;
        DateOfBirth = dateOfBirth;
        Page = page;
        PageSize = pageSize;
    }
}

public sealed record EmployeeBenefitAttributeSearchQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;
    public string? Search { get; init; }

    public EmployeeBenefitAttributeSearchQuery(int page = 1, int pageSize = 25, string? search = null)
    {
        Page = page;
        PageSize = pageSize;
        Search = search;
    }
}
