namespace CbBenefitRuleEngineBlazor.Application.Contracts;

public sealed record PageQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;
    public string? Search { get; init; }
    public string? SearchTerm
    {
        get => Search;
        init => Search = value;
    }

    public PageQuery()
    {
    }

    public PageQuery(int page, int pageSize, string? search = null)
    {
        Page = page;
        PageSize = pageSize;
        Search = search;
    }
}

public sealed record EmployeeSearchQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;
    public string? Search { get; init; }
    public string? SearchTerm
    {
        get => Search;
        init => Search = value;
    }
    public string? EmployeeCode { get; init; }
    public string? FullName { get; init; }
    public string? Account { get; init; }

    public EmployeeSearchQuery()
    {
    }

    public EmployeeSearchQuery(int page, int pageSize, string? search = null)
    {
        Page = page;
        PageSize = pageSize;
        Search = search;
    }
}

public sealed record PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public int TotalItems => TotalCount;

    public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}
