using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IEmployeeBenefitService
{
    Task<PagedResult<EmployeeBenefit>> SearchAsync(EmployeeBenefitSearchQuery query, CancellationToken cancellationToken);
    Task<EmployeeBenefitDetailModel?> GetEmployeeDetailAsync(Guid employeeId, CancellationToken cancellationToken);
    Task<EmployeeBenefit> SaveAsync(EmployeeBenefit item, CancellationToken cancellationToken);
    Task<EmployeeBenefitAttribute> SaveAttributeAsync(EmployeeBenefitAttribute item, CancellationToken cancellationToken);
}
