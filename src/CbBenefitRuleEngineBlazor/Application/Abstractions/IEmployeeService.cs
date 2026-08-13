using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IEmployeeService
{
    Task<PagedResult<Employee>> SearchEmployeesAsync(EmployeeSearchQuery query, CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken cancellationToken);
}
