using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockEmployeeService : IEmployeeService
{
    private readonly InMemoryAppStore _store;

    public MockEmployeeService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<PagedResult<Employee>> SearchEmployeesAsync(
        EmployeeSearchQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            IEnumerable<Employee> filtered = _store.Employees;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                filtered = filtered.Where(item =>
                    SearchText(item).Contains(query.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(query.EmployeeCode))
            {
                filtered = filtered.Where(item =>
                    item.EmployeeCode.Contains(query.EmployeeCode, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(query.FullName))
            {
                filtered = filtered.Where(item =>
                    item.FullName.Contains(query.FullName, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(query.Account))
            {
                filtered = filtered.Where(item =>
                    (item.Account ?? string.Empty).Contains(query.Account, StringComparison.OrdinalIgnoreCase));
            }

            var pageQuery = new PageQuery(query.Page, query.PageSize);
            return Task.FromResult(Page(filtered.ToArray(), pageQuery, _ => string.Empty));
        }
    }

    public Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(_store.Employees.FirstOrDefault(item => item.Id == id));
        }
    }

    private static string SearchText(Employee item) =>
        $"{item.EmployeeCode} {item.EmployeeId} {item.FullName} {item.Account}";

    private static PagedResult<Employee> Page(
        IReadOnlyCollection<Employee> source,
        PageQuery query,
        Func<Employee, string> searchText)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 25 : query.PageSize;
        var filtered = string.IsNullOrWhiteSpace(query.Search)
            ? source.ToList()
            : source.Where(item => searchText(item).Contains(query.Search, StringComparison.OrdinalIgnoreCase)).ToList();
        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToArray();

        return new PagedResult<Employee>(items, filtered.Count, page, pageSize);
    }
}
